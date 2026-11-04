using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios
{
    public interface IRepositorioReconocimiento
    {
        Task<(int total, IEnumerable<Reconocimiento> datos)> ListarAsync(int limite);
        Task<(int total, IEnumerable<Reconocimiento> datos)> ListarPorDocenteAsync(int docente, int limite);
        Task<Reconocimiento?> ObtenerPorIdAsync(int id);
        Task<int> CrearAsync(Reconocimiento reconocimiento);
        Task<List<Reconocimiento>> CrearLoteAsync(int docente, IReadOnlyList<Reconocimiento> filas);
        Task<int> ReemplazarAsync(Reconocimiento reconocimiento);
        Task<int> ActualizarParcialAsync(Reconocimiento reconocimiento, IReadOnlyCollection<string> campos);
        Task<int> RetirarAsync(int id);
    }
}
