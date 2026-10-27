using System.Text.Json.Serialization;

namespace GestionProfesoral.Api.Modelos
{
    public class Docente
    {
        [JsonPropertyName("cedula")]
        public int Cedula { get; set; }

        [JsonPropertyName("nombres")]
        public string Nombres { get; set; } = string.Empty;

        [JsonPropertyName("apellidos")]
        public string Apellidos { get; set; } = string.Empty;

        [JsonPropertyName("genero")]
        public string Genero { get; set; } = string.Empty;

        [JsonPropertyName("cargo")]
        public string Cargo { get; set; } = string.Empty;

        [JsonPropertyName("fechaNacimiento")]
        public string FechaNacimiento { get; set; } = string.Empty;

        [JsonPropertyName("correo")]
        public string Correo { get; set; } = string.Empty;

        [JsonPropertyName("telefono")]
        public string Telefono { get; set; } = string.Empty;

        [JsonPropertyName("urlCvlac")]
        public string UrlCvlac { get; set; } = string.Empty;

        [JsonPropertyName("fechaActualizacion")]
        public string FechaActualizacion { get; set; } = string.Empty;

        [JsonPropertyName("escalafon")]
        public string Escalafon { get; set; } = string.Empty;

        [JsonPropertyName("perfil")]
        public string Perfil { get; set; } = string.Empty;

        [JsonPropertyName("catMinciencia")]
        public string? CatMinciencia { get; set; }

        [JsonPropertyName("convMinciencia")]
        public string ConvMinciencia { get; set; } = string.Empty;

        [JsonPropertyName("nacionalidad")]
        public string Nacionalidad { get; set; } = string.Empty;

        [JsonPropertyName("lineaInvestigacionPrincipal")]
        public int? LineaInvestigacionPrincipal { get; set; }

        [JsonPropertyName("totalEstudios")]
        public int TotalEstudios { get; set; } = 0;

        [JsonPropertyName("activo")]
        public bool Activo { get; set; } = true;
    }
}
