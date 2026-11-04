using System.Text.Json.Serialization;

namespace GestionProfesoral.Api.Modelos
{
    // GET /api/docentes/{cedula}: el docente más todo su detalle activo
    // (6_contracts.md). Las listas vacías se serializan como [].
    public class DocenteDetalle : Docente
    {
        [JsonPropertyName("estudiosRealizados")]
        public List<EstudioRealizadoDetalle> EstudiosRealizados { get; set; } = new();

        [JsonPropertyName("evaluacionesDocente")]
        public List<EvaluacionDocente> EvaluacionesDocente { get; set; } = new();

        [JsonPropertyName("experiencias")]
        public List<Experiencia> Experiencias { get; set; } = new();

        [JsonPropertyName("reconocimientos")]
        public List<Reconocimiento> Reconocimientos { get; set; } = new();
    }
}
