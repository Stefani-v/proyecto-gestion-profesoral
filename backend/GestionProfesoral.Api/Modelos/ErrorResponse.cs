using System.Text.Json.Serialization;

namespace GestionProfesoral.Api.Modelos;

// Sobre de error estándar de toda la API (Artículo 9 de la constitución).
//
//   · Errores 400 / 404 / 409 / 500 → {"error": ..., "mensaje": ...}
//   · Error de validación 422       → {"error": "validacion", "detalles": [...]}
//
// El campo que no aplique NO se serializa (WhenWritingNull), para coincidir
// exactamente con los ejemplos del 6_contracts.md.
public class ErrorResponse
{
    // Categoría del error en snake_case: "validacion", "no_encontrado",
    // "conflicto", "peticion_invalida", "error_interno".
    public string Error { get; set; } = "";

    // Descripción legible — solo en los errores que NO son de validación.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Mensaje { get; set; }

    // Lista campo a campo — solo en el 422.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<DetalleValidacion>? Detalles { get; set; }
}

// Un problema concreto de un campo, dentro del sobre de un 422.
// Ejemplo: {"campo": "facultad", "mensaje": "El campo facultad es obligatorio."}
// Vive en ESTE archivo porque es una pieza del propio sobre de error — el
// 3_plan.md no lista un archivo aparte para ella en Modelos/.
public class DetalleValidacion
{
    // Nombre del campo en camelCase, tal como lo conoce el frontend.
    public string Campo { get; set; } = "";

    // Mensaje en español, listo para mostrarse junto al input que falló.
    public string Mensaje { get; set; } = "";

    // Constructor vacío: lo pide el serializador JSON.
    public DetalleValidacion()
    {
    }

    // Constructor cómodo para el servicio, que reporta errores campo a campo.
    public DetalleValidacion(string campo, string mensaje)
    {
        Campo = campo;
        Mensaje = mensaje;
    }
}
