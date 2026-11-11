using System.Text.Json.Serialization;

namespace GestionProfesoral.Api.Modelos
{
    // Elemento de un desplegable: `clave` es el valor que viaja a la API y
    // `etiqueta` lo que ve el usuario. Se sirve desde /api/opciones/{recurso}.
    public class Opcion
    {
        [JsonPropertyName("clave")]
        public object Clave { get; set; } = string.Empty;

        [JsonPropertyName("etiqueta")]
        public string Etiqueta { get; set; } = string.Empty;
    }
}
