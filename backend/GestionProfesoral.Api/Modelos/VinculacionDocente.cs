using System.Text.Json.Serialization;

namespace GestionProfesoral.Api.Modelos
{
    public class VinculacionDocente
    {
        [JsonPropertyName("docente")]
        public int Docente { get; set; }

        [JsonPropertyName("programa")]
        public int Programa { get; set; }

        [JsonPropertyName("dedicacion")]
        public string Dedicacion { get; set; } = string.Empty;

        [JsonPropertyName("modalidad")]
        public string Modalidad { get; set; } = string.Empty;

        [JsonPropertyName("fechaIngreso")]
        public string FechaIngreso { get; set; } = string.Empty;

        [JsonPropertyName("fechaSalida")]
        public string? FechaSalida { get; set; }

        [JsonPropertyName("activo")]
        public bool Activo { get; set; } = true;
    }
}
