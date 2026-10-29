using System.Text.Json.Serialization;

namespace GestionProfesoral.Api.Modelos
{
    public class Experiencia
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("nombreCargo")]
        public string NombreCargo { get; set; } = string.Empty;

        [JsonPropertyName("institucion")]
        public string Institucion { get; set; } = string.Empty;

        [JsonPropertyName("tipo")]
        public string Tipo { get; set; } = string.Empty;

        [JsonPropertyName("fechaInicio")]
        public string FechaInicio { get; set; } = string.Empty;

        [JsonPropertyName("fechaFin")]
        public string? FechaFin { get; set; }

        [JsonPropertyName("docente")]
        public int Docente { get; set; }

        [JsonPropertyName("activo")]
        public bool Activo { get; set; } = true;
    }
}
