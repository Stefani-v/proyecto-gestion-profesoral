using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios
{
    public interface IRepositorioVinculacionDocente
    {
        Task<(int total, IEnumerable<VinculacionDocente> datos)> ListarAsync(int limite);
        Task<VinculacionDocente?> ObtenerAsync(int docente, int programa);
        Task<bool> ExisteParejaAsync(int docente, int programa);
        Task<bool> ExisteParejaActivaORetiradaAsync(int docente, int programa);
        Task<int> CrearAsync(VinculacionDocente vinculacion);
        Task<int> ReemplazarAsync(VinculacionDocente vinculacion);
        Task<int> ActualizarParcialAsync(VinculacionDocente vinculacion, IReadOnlyCollection<string> campos);
        Task<int> RetirarAsync(int docente, int programa);
    }
}
