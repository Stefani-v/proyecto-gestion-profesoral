using System.Text.Json.Serialization;

namespace GestionProfesoral.Api.Modelos;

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


public class DetalleValidacion
{
    public string Campo { get; set; } = "";

    public string Mensaje { get; set; } = "";

    // Constructor vacío.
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