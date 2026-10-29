using System.Text.Json.Serialization;

namespace GestionProfesoral.Api.Modelos
{
    public class EvaluacionDocente
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("calificacion")]
        public double Calificacion { get; set; }

        [JsonPropertyName("semestre")]
        public string Semestre { get; set; } = string.Empty;

        [JsonPropertyName("docente")]
        public int Docente { get; set; }

        [JsonPropertyName("activo")]
        public bool Activo { get; set; } = true;
    }
}
