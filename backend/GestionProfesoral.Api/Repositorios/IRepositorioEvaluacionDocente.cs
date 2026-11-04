using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios
{
    public interface IRepositorioEvaluacionDocente
    {
        Task<(int total, IEnumerable<EvaluacionDocente> datos)> ListarAsync(int limite);
        Task<(int total, IEnumerable<EvaluacionDocente> datos)> ListarPorDocenteAsync(int docente, int limite);
        Task<EvaluacionDocente?> ObtenerPorIdAsync(int id);
        Task<int> CrearAsync(EvaluacionDocente evaluacion);
        Task<List<EvaluacionDocente>> CrearLoteAsync(int docente, IReadOnlyList<EvaluacionDocente> filas);
        Task<int> ReemplazarAsync(EvaluacionDocente evaluacion);
        Task<int> ActualizarParcialAsync(EvaluacionDocente evaluacion, IReadOnlyCollection<string> campos);
        Task<int> RetirarAsync(int id);
    }
}
