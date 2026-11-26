using System.Text.Json;
using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using Microsoft.Data.SqlClient;

namespace GestionProfesoral.Api.Middleware;

// Convierte cada excepción del negocio en su código HTTP con el sobre de
// errores del Artículo 9. Es la única pieza que traduce excepciones → HTTP,
// así los controladores no repiten try/catch (3_plan.md).
public class ManejadorErroresMiddleware
{
    // Opciones de serialización: camelCase (la forma de JSON que espera el frontend).
    private static readonly JsonSerializerOptions OpcionesJson = new(JsonSerializerDefaults.Web);

    // El siguiente eslabón de la tubería: el resto de la petición.
    private readonly RequestDelegate _siguiente;

    // Log del servidor: ahí quedan los errores reales (nunca van en la respuesta).
    private readonly ILogger<ManejadorErroresMiddleware> _registro;

    public ManejadorErroresMiddleware(RequestDelegate siguiente, ILogger<ManejadorErroresMiddleware> registro)
    {
        _siguiente = siguiente;
        _registro = registro;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        try
        {
            await _siguiente(contexto);     // deja correr la petición hasta el controlador
        }
        catch (ValidacionExcepcion excepcion)
        {
            // 422: datos con forma inválida → {error, detalles} (sin "mensaje", según contrato)
            await Responder(contexto, StatusCodes.Status422UnprocessableEntity,
                new ErrorResponse { Error = "validacion", Detalles = excepcion.Detalles });
        }
        catch (NoAutenticadoExcepcion excepcion)
        {
            // 401: credenciales o token inválidos.
            if (!contexto.Response.HasStarted)
            {
                contexto.Response.Headers["WWW-Authenticate"] = "Bearer";
            }
            await Responder(contexto, StatusCodes.Status401Unauthorized,
                new ErrorResponse { Error = "no_autenticado", Mensaje = excepcion.Message });
        }
        catch (NoEncontradoExcepcion excepcion)
        {
            // 404: no existe o está retirado
            await Responder(contexto, StatusCodes.Status404NotFound,
                new ErrorResponse { Error = "no_encontrado", Mensaje = excepcion.Message });
        }
        catch (ConflictoExcepcion excepcion)
        {
            // 409: identificador natural ya ocupado (D-v1-4)
            await Responder(contexto, StatusCodes.Status409Conflict,
                new ErrorResponse { Error = "conflicto", Mensaje = excepcion.Message });
        }
        catch (ArgumentException excepcion)
        {
            // 400: la petición fue mal formada de otra forma (Artículo 9)
            await Responder(contexto, StatusCodes.Status400BadRequest,
                new ErrorResponse { Error = "peticion_invalida", Mensaje = excepcion.Message });
        }
        catch (SqlException excepcion) when (excepcion.Number is 547 or 2627 or 2601 or 50000)
        {
            // Conflictos de integridad que la base detecta antes que el servicio:
            // 547 = FK, 2627/2601 = clave duplicada, 50000 = THROW de negocio.
            string mensaje = excepcion.Number switch
            {
                547 => "La operación viola una relación con otro registro.",
                2627 or 2601 => "Ya existe un registro con ese identificador.",
                _ => excepcion.Message.Split('\n')[0].Trim()
            };

            await Responder(contexto, StatusCodes.Status409Conflict,
                new ErrorResponse { Error = "conflicto", Mensaje = mensaje });
        }
        catch (Exception excepcion)
        {
            // Historia 9: el detalle del motor (SqlException y compañía) JAMÁS sale
            // al exterior. Se registra en el log del servidor y el cliente ve un
            // 500 genérico y amigable.
            _registro.LogError(excepcion, "Error no controlado al atender {Ruta}", contexto.Request.Path);

            await Responder(contexto, StatusCodes.Status500InternalServerError,
                new ErrorResponse
                {
                    Error = "error_interno",
                    Mensaje = "Ocurrió un error inesperado al procesar la solicitud."
                });
        }
    }

    // Escribe la respuesta en JSON con el código de estado indicado.
    private static async Task Responder(HttpContext contexto, int codigo, ErrorResponse cuerpo)
    {
        // Si la respuesta ya empezó a salirse, no se puede reescribir: se respeta.
        if (contexto.Response.HasStarted)
        {
            return;
        }

        contexto.Response.StatusCode = codigo;                                  // el código HTTP
        contexto.Response.ContentType = "application/json; charset=utf-8";      // siempre JSON

        string json = JsonSerializer.Serialize(cuerpo, OpcionesJson);           // camelCase
        await contexto.Response.WriteAsync(json);                               // y fuera
    }
}
