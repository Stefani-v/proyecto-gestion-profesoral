using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios
{
    public interface IRepositorioInteresFuturo
    {
        Task<(int total, IEnumerable<InteresFuturo> datos)> ListarAsync(int limite);
        Task<InteresFuturo?> ConsultarAsync(int docente, string terminoClave);
        Task<bool> ExisteParejaAsync(int docente, string terminoClave);
        Task<bool> ExisteParejaActivaORetiradaAsync(int docente, string terminoClave);
        Task<int> CrearAsync(InteresFuturo interes);
        Task<int> RetirarAsync(int docente, string terminoClave);
    }
}
