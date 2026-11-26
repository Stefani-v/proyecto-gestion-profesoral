using GestionProfesoral.Api.Atributos;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Servicios;
using System.Text.Json;

namespace GestionProfesoral.Api.Middleware;

// Cierra la API por defecto: toda ruta bajo /api/ distinta de las anónimas
// exige sesión válida y, si el endpoint declara [RequierePermiso], el permiso
// consultado en vivo contra la base (criterios 6, 7 y 9 de la v3).
public class ControlAccesoMiddleware
{
    private static readonly JsonSerializerOptions OpcionesJson = new(JsonSerializerDefaults.Web);

    private readonly RequestDelegate _siguiente;

    public ControlAccesoMiddleware(RequestDelegate siguiente) => _siguiente = siguiente;

    public async Task InvokeAsync(HttpContext contexto, IAccesoServicio acceso)
    {
        string ruta = contexto.Request.Path.Value ?? "";

        // Solo las rutas bajo /api/ están protegidas; "/" y "/swagger" siguen
        // anónimas (contrato §7).
        if (!ruta.StartsWith("/api/", StringComparison.OrdinalIgnoreCase))
        {
            await _siguiente(contexto);
            return;
        }

        var endpoint = contexto.GetEndpoint();

        // Sin endpoint (404 real) dejamos que el pipeline responda 404.
        if (endpoint is null)
        {
            await _siguiente(contexto);
            return;
        }

        // [AllowAnonymous]: el endpoint se salta toda la verificación.
        if (endpoint.Metadata.GetMetadata<Microsoft.AspNetCore.Authorization.AllowAnonymousAttribute>() is not null)
        {
            await _siguiente(contexto);
            return;
        }

        var requiere = endpoint.Metadata.GetMetadata<RequierePermisoAttribute>();
        bool soloAutenticado = endpoint.Metadata.GetMetadata<SoloAutenticadoAttribute>() is not null;

        // Deny by default: si el endpoint no declaró acceso, 403.
        if (requiere is null && !soloAutenticado)
        {
            await Responder(contexto, StatusCodes.Status403Forbidden,
                new ErrorResponse { Error = "prohibido", Mensaje = "No tiene permiso para esta operación." });
            return;
        }

        // Sin sesión válida → 401.
        if (contexto.User?.Identity?.IsAuthenticated != true)
        {
            contexto.Response.Headers["WWW-Authenticate"] = "Bearer";
            await Responder(contexto, StatusCodes.Status401Unauthorized,
                new ErrorResponse { Error = "no_autenticado", Mensaje = "Debe iniciar sesión." });
            return;
        }

        string? username = contexto.User.FindFirst("unique_name")?.Value
                        ?? contexto.User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value
                        ?? contexto.User.Identity?.Name;

        if (string.IsNullOrWhiteSpace(username))
        {
            contexto.Response.Headers["WWW-Authenticate"] = "Bearer";
            await Responder(contexto, StatusCodes.Status401Unauthorized,
                new ErrorResponse { Error = "no_autenticado", Mensaje = "Debe iniciar sesión." });
            return;
        }

        // [SoloAutenticado]: basta con estar autenticado.
        if (soloAutenticado)
        {
            await _siguiente(contexto);
            return;
        }

        // [RequierePermiso]: se consulta en vivo contra la base.
        string estado = await acceso.VerificarAsync(username, requiere!.Clave);

        switch (estado)
        {
            case "permitido":
                await _siguiente(contexto);
                return;
            case "inactivo":
            case "desconocido":
                contexto.Response.Headers["WWW-Authenticate"] = "Bearer";
                await Responder(contexto, StatusCodes.Status401Unauthorized,
                    new ErrorResponse { Error = "no_autenticado", Mensaje = "Debe iniciar sesión." });
                return;
            default: // "sin_permiso" o cualquier otro valor
                await Responder(contexto, StatusCodes.Status403Forbidden,
                    new ErrorResponse { Error = "prohibido", Mensaje = "No tiene permiso para esta operación." });
                return;
        }
    }

    private static async Task Responder(HttpContext contexto, int codigo, ErrorResponse cuerpo)
    {
        if (contexto.Response.HasStarted)
        {
            return;
        }
        contexto.Response.StatusCode = codigo;
        contexto.Response.ContentType = "application/json; charset=utf-8";
        string json = JsonSerializer.Serialize(cuerpo, OpcionesJson);
        await contexto.Response.WriteAsync(json);
    }
}
