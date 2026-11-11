using System.Text.Json;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Middleware;

// C12 / 6_contracts.md: `activo` y `totalEstudios` nunca se aceptan en un body.
// Este middleware revisa el JSON antes de que MVC lo bindee y responde 422 con
// el sobre {error, detalles}. Se aplica a POST/PUT/PATCH con cuerpo JSON.
public class CamposSoloLecturaMiddleware
{
    private static readonly JsonSerializerOptions OpcionesJson = new(JsonSerializerDefaults.Web);
    private static readonly string[] CamposProhibidos = { "activo", "totalEstudios", "total_estudios" };

    private readonly RequestDelegate _siguiente;

    public CamposSoloLecturaMiddleware(RequestDelegate siguiente)
    {
        _siguiente = siguiente;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        bool esEscritura = HttpMethods.IsPost(contexto.Request.Method)
            || HttpMethods.IsPut(contexto.Request.Method)
            || HttpMethods.IsPatch(contexto.Request.Method);

        if (!esEscritura || contexto.Request.ContentLength is null or 0)
        {
            await _siguiente(contexto);
            return;
        }

        contexto.Request.EnableBuffering();

        string cuerpo;
        using (var lector = new StreamReader(contexto.Request.Body, leaveOpen: true))
        {
            cuerpo = await lector.ReadToEndAsync();
        }
        contexto.Request.Body.Position = 0;

        string? campo = BuscarCampoProhibido(cuerpo);
        if (campo is null)
        {
            await _siguiente(contexto);
            return;
        }

        var respuesta = new ErrorResponse
        {
            Error = "validacion",
            Detalles = new List<DetalleValidacion>
            {
                new(campo, $"El campo {campo} no es editable.")
            }
        };

        contexto.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        contexto.Response.ContentType = "application/json; charset=utf-8";
        await contexto.Response.WriteAsync(JsonSerializer.Serialize(respuesta, OpcionesJson));
    }

    private static string? BuscarCampoProhibido(string cuerpo)
    {
        try
        {
            using var documento = JsonDocument.Parse(cuerpo);
            return BuscarEnElemento(documento.RootElement);
        }
        catch (JsonException)
        {
            // Un JSON malformado lo reporta MVC con su propio 422.
        }

        return null;
    }

    // El contrato aplica a cualquier body, también a los anidados
    // ({filas:[{activo:true}]}), así que se recorre todo el árbol.
    private static string? BuscarEnElemento(JsonElement elemento)
    {
        switch (elemento.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var propiedad in elemento.EnumerateObject())
                {
                    foreach (var prohibido in CamposProhibidos)
                    {
                        if (string.Equals(propiedad.Name, prohibido, StringComparison.OrdinalIgnoreCase))
                        {
                            return prohibido;
                        }
                    }

                    string? anidado = BuscarEnElemento(propiedad.Value);
                    if (anidado is not null)
                    {
                        return anidado;
                    }
                }

                break;

            case JsonValueKind.Array:
                foreach (var item in elemento.EnumerateArray())
                {
                    string? anidado = BuscarEnElemento(item);
                    if (anidado is not null)
                    {
                        return anidado;
                    }
                }

                break;
        }

        return null;
    }
}
