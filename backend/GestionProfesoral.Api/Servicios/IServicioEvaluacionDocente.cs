using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Servicios
{
    public interface IServicioEvaluacionDocente
    {
        Task<object> ListarAsync(int? limite);
        Task<EvaluacionDocente> ObtenerPorIdAsync(int id);
        Task<EvaluacionDocente> CrearAsync(EvaluacionDocente evaluacion);
        Task<EvaluacionDocente> ReemplazarAsync(int id, EvaluacionDocente evaluacion);
        Task<EvaluacionDocente> ActualizarParcialAsync(int id, Dictionary<string, object?> campos);
        Task EliminarAsync(int id);
    }
}
