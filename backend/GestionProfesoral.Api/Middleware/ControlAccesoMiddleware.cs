using GestionProfesoral.Api.Atributos;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Servicios;
using System.Text.Json;

namespace GestionProfesoral.Api.Middleware;

// Cierra la API por defecto: toda ruta bajo /api/ distinta de las anonimas
// exige sesion valida y, si el endpoint declara [RequierePermiso], el permiso
// consultado en vivo contra la base (criterios 6, 7 y 9 de la v3).
public class ControlAccesoMiddleware
{
    private static readonly JsonSerializerOptions OpcionesJson = new(JsonSerializerDefaults.Web);

    private readonly RequestDelegate _siguiente;

    public ControlAccesoMiddleware(RequestDelegate siguiente) => _siguiente = siguiente;

    public async Task InvokeAsync(HttpContext contexto, IAccesoServicio acceso)
    {
        string ruta = contexto.Request.Path.Value ?? "";

        // Solo las rutas bajo /api/ estan protegidas; "/" y "/swagger" siguen
        // anonimas (contrato seccion 7).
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

        // [AllowAnonymous]: el endpoint se salta toda la verificacion.
        if (endpoint.Metadata.GetMetadata<Microsoft.AspNetCore.Authorization.AllowAnonymousAttribute>() is not null)
        {
            await _siguiente(contexto);
            return;
        }

        var requiere = endpoint.Metadata.GetMetadata<RequierePermisoAttribute>();
        bool soloAutenticado = endpoint.Metadata.GetMetadata<SoloAutenticadoAttribute>() is not null;

        // Los endpoints generados por el router para "405 Method Not Allowed"
        // no llevan atributo de acceso: se dejan pasar para que el pipeline
        // responda 405 con el cuerpo correspondiente.
        bool es405 = string.Equals(endpoint.DisplayName, "405 HTTP Method Not Supported", StringComparison.Ordinal);
        if (es405)
        {
            await _siguiente(contexto);
            return;
        }

        // Deny by default: si el endpoint no declaro acceso, 403.
        if (requiere is null && !soloAutenticado)
        {
            await Responder(contexto, StatusCodes.Status403Forbidden,
                new ErrorResponse { Error = "prohibido", Mensaje = "No tiene permiso para esta operacion." });
            return;
        }

        // Sin sesion valida -> 401.
        if (contexto.User?.Identity?.IsAuthenticated != true)
        {
            contexto.Response.Headers["WWW-Authenticate"] = "Bearer";
            await Responder(contexto, StatusCodes.Status401Unauthorized,
                new ErrorResponse { Error = "no_autenticado", Mensaje = "Debe iniciar sesion." });
            return;
        }

        string? username = contexto.User.FindFirst("unique_name")?.Value
                        ?? contexto.User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value
                        ?? contexto.User.Identity?.Name;

        if (string.IsNullOrWhiteSpace(username))
        {
            contexto.Response.Headers["WWW-Authenticate"] = "Bearer";
            await Responder(contexto, StatusCodes.Status401Unauthorized,
                new ErrorResponse { Error = "no_autenticado", Mensaje = "Debe iniciar sesion." });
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
                    new ErrorResponse { Error = "no_autenticado", Mensaje = "Debe iniciar sesion." });
                return;
            default: // "sin_permiso" o cualquier otro valor
                await Responder(contexto, StatusCodes.Status403Forbidden,
                    new ErrorResponse { Error = "prohibido", Mensaje = "No tiene permiso para esta operacion." });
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
