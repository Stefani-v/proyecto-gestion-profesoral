using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios
{
    public interface IRepositorioExperiencia
    {
        Task<(int total, IEnumerable<Experiencia> datos)> ListarAsync(int limite);
        Task<Experiencia?> ObtenerPorIdAsync(int id);
        Task<int> CrearAsync(Experiencia experiencia);
        Task<int> ReemplazarAsync(Experiencia experiencia);
        Task<int> ActualizarParcialAsync(Experiencia experiencia, IReadOnlyCollection<string> campos);
        Task<int> RetirarAsync(int id);
    }
}
