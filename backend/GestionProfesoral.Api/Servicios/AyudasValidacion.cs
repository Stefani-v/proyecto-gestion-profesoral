using System.Globalization;
using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Servicios;

// Auxiliares de validación compartidos por los servicios de la v2 de Santiago.
// No contienen reglas de negocio: solo las comprobaciones que se repiten en
// todos los recursos (límite, obligatorios, fechas y el disparo del 422).
internal static class AyudasValidacion
{
    // ?limite= → entero entre 1 y 100; ausente → 20 (regla global de la v2).
    public static int Limite(string? texto)
    {
        if (texto is null)
        {
            return 20;
        }

        if (!int.TryParse(texto, NumberStyles.Integer, CultureInfo.InvariantCulture, out int limite))
        {
            throw new ValidacionExcepcion(
                new DetalleValidacion("limite", "El límite debe ser un número entero."));
        }

        if (limite < 1 || limite > 100)
        {
            throw new ValidacionExcepcion(
                new DetalleValidacion("limite", "El límite debe estar entre 1 y 100."));
        }

        return limite;
    }

    public static void ObligatorioTexto(List<DetalleValidacion> detalles, string campo, string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            detalles.Add(new DetalleValidacion(campo, $"El campo {campo} es obligatorio."));
        }
    }

    public static void ObligatorioEntero(List<DetalleValidacion> detalles, string campo, int? valor)
    {
        if (valor is null)
        {
            detalles.Add(new DetalleValidacion(campo, $"El campo {campo} es obligatorio."));
        }
    }

    public static void ObligatorioBooleano(List<DetalleValidacion> detalles, string campo, bool? valor)
    {
        if (valor is null)
        {
            detalles.Add(new DetalleValidacion(campo, $"El campo {campo} es obligatorio."));
        }
    }

    // Lee una fecha SOLO en formato estricto "YYYY-MM-DD".
    public static DateOnly? Fecha(List<DetalleValidacion> detalles, string campo,
        string? valor, string mensajeDeError)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            return null;
        }

        if (DateOnly.TryParseExact(valor, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateOnly fecha))
        {
            return fecha;
        }

        detalles.Add(new DetalleValidacion(campo, mensajeDeError));
        return null;
    }

    // fechaFin no puede ser anterior a fechaInicio.
    public static void FechaFinNoAnterior(List<DetalleValidacion> detalles, string campoFin,
        DateOnly? fechaInicio, DateOnly? fechaFin)
    {
        if (fechaInicio is not null && fechaFin is not null && fechaFin < fechaInicio)
        {
            detalles.Add(new DetalleValidacion(campoFin,
                "La fecha de fin no puede ser anterior a la fecha de inicio."));
        }
    }

    // Campo de solo lectura enviado en el body → 422.
    public static void NoEditableBooleano(List<DetalleValidacion> detalles, string campo, bool? enviado)
    {
        if (enviado is not null)
        {
            detalles.Add(new DetalleValidacion(campo, $"El campo {campo} no es editable."));
        }
    }

    public static void NoEditableEntero(List<DetalleValidacion> detalles, string campo, int? enviado)
    {
        if (enviado is not null)
        {
            detalles.Add(new DetalleValidacion(campo, $"El campo {campo} no es editable."));
        }
    }

    // La clave va en la URL: si el body la repite, tiene que coincidir.
    public static void ClaveCoincideConUrl(List<DetalleValidacion> detalles, string campo,
        int? enviado, int claveUrl)
    {
        if (enviado is not null && enviado != claveUrl)
        {
            detalles.Add(new DetalleValidacion(campo,
                $"El campo {campo} no coincide con la clave de la URL."));
        }
    }

    public static void LanzarSiHayDetalles(List<DetalleValidacion> detalles)
    {
        if (detalles.Count > 0)
        {
            throw new ValidacionExcepcion(detalles);   // → 422 vía middleware
        }
    }
}
