using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios
{
    public interface IRepositorioRedDocente
    {
        Task<(int total, IEnumerable<RedDocente> datos)> ListarAsync(int limite);
        Task<RedDocente?> ObtenerAsync(int red, int docente);
        Task<bool> ExisteParejaActivaORetiradaAsync(int red, int docente);
        Task<int> CrearAsync(RedDocente redDocente);
        Task<int> ReemplazarAsync(RedDocente redDocente);
        Task<int> ActualizarParcialAsync(RedDocente redDocente, IReadOnlyCollection<string> campos);
        Task<int> RetirarAsync(int red, int docente);
    }
}
