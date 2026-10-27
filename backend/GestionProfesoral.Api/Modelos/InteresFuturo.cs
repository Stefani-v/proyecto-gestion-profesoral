using System.Text.Json.Serialization;

namespace GestionProfesoral.Api.Modelos
{
    public class InteresFuturo
    {
        [JsonPropertyName("docente")]
        public int Docente { get; set; }

        [JsonPropertyName("terminoClave")]
        public string TerminoClave { get; set; } = string.Empty;

        [JsonPropertyName("activo")]
        public bool Activo { get; set; } = true;
    }
}
