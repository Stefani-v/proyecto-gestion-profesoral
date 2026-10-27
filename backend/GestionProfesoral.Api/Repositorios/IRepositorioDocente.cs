using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios
{
    public interface IRepositorioDocente
    {
        Task<(int total, IEnumerable<Docente> datos)> ListarAsync(int limite);
        Task<Docente?> ObtenerPorCedulaAsync(int cedula);
        Task<bool> ExisteCedulaActivaORetiradaAsync(int cedula);
        Task<int> CrearAsync(Docente docente);
        Task<int> ReemplazarAsync(Docente docente);
        Task<int> ActualizarParcialAsync(Docente docente, IReadOnlyCollection<string> campos);
        Task<int> RetirarAsync(int cedula);
        Task<bool> TieneAsociadosActivosAsync(int cedula);
    }
}
