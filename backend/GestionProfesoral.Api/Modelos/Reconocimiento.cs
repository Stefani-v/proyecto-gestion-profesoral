using System.Text.Json.Serialization;

namespace GestionProfesoral.Api.Modelos
{
    public class Reconocimiento
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("tipo")]
        public string Tipo { get; set; } = string.Empty;

        [JsonPropertyName("fecha")]
        public string Fecha { get; set; } = string.Empty;

        [JsonPropertyName("institucion")]
        public string Institucion { get; set; } = string.Empty;

        [JsonPropertyName("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [JsonPropertyName("ambito")]
        public string Ambito { get; set; } = string.Empty;

        [JsonPropertyName("docente")]
        public int Docente { get; set; }

        [JsonPropertyName("activo")]
        public bool Activo { get; set; } = true;
    }
}
