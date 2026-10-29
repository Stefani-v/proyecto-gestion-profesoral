using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Excepciones;

// Se lanza cuando la petición tiene errores de validación.
// El Middleware la traduce a HTTP 422 con el sobre {error, detalles} (Artículo 9).
public class ValidacionExcepcion : Exception
{
    // Detalle campo a campo: [{campo, mensaje}, ...] — así el frontend puede
    // mostrar el error junto al input que lo provocó.
    public List<DetalleValidacion> Detalles { get; }

    // Constructor principal: uno o varios problemas en una sola respuesta.
    public ValidacionExcepcion(List<DetalleValidacion> detalles)
        : base("La petición no pasó las validaciones.")   // mensaje genérico de respaldo
    {
        Detalles = detalles;
    }

    // Atajo para el caso más común: un solo campo con un solo problema.
    public ValidacionExcepcion(DetalleValidacion detalle)
        : this(new List<DetalleValidacion> { detalle })
    {
    }

    public ValidacionExcepcion(string mensaje)
        : this(new List<DetalleValidacion> { new DetalleValidacion("general", mensaje) })
    {
    }
}
