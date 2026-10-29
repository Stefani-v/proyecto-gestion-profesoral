using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios
{
    public interface IRepositorioEvaluacionDocente
    {
        Task<(int total, IEnumerable<EvaluacionDocente> datos)> ListarAsync(int limite);
        Task<EvaluacionDocente?> ObtenerPorIdAsync(int id);
        Task<int> CrearAsync(EvaluacionDocente evaluacion);
        Task<int> ReemplazarAsync(EvaluacionDocente evaluacion);
        Task<int> ActualizarParcialAsync(EvaluacionDocente evaluacion, IReadOnlyCollection<string> campos);
        Task<int> RetirarAsync(int id);
    }
}
