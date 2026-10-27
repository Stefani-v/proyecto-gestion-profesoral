using System.Text.Json.Serialization;

namespace GestionProfesoral.Api.Modelos
{
    public class RedDocente
    {
        [JsonPropertyName("red")]
        public int Red { get; set; }

        [JsonPropertyName("docente")]
        public int Docente { get; set; }

        [JsonPropertyName("fechaInicio")]
        public string FechaInicio { get; set; } = string.Empty;

        [JsonPropertyName("fechaFin")]
        public string? FechaFin { get; set; }

        [JsonPropertyName("actDestacadas")]
        public string ActDestacadas { get; set; } = string.Empty;

        [JsonPropertyName("activo")]
        public bool Activo { get; set; } = true;
    }
}
