using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;

namespace GestionProfesoral.Api.Servicios
{
    public interface IServicioEvaluacionDocente
    {
        Task<PagedResult<EvaluacionDocente>> ListarAsync(string? limite);
        Task<PagedResult<EvaluacionDocente>> ListarPorDocenteAsync(int cedula, string? limite);
        Task<List<EvaluacionDocente>> CrearLoteAsync(int cedula, CrearEvaluacionesDocenteLotePeticion peticion);
        Task<EvaluacionDocente> ObtenerPorIdAsync(int id);
        Task<EvaluacionDocente> CrearAsync(EvaluacionDocente evaluacion);
        Task<EvaluacionDocente> ReemplazarAsync(int id, EvaluacionDocente evaluacion);
        Task<EvaluacionDocente> ActualizarParcialAsync(int id, Dictionary<string, object?> campos);
        Task EliminarAsync(int id);
    }
}
