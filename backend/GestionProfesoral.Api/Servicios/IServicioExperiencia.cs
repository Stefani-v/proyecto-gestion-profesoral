using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;

namespace GestionProfesoral.Api.Servicios
{
    public interface IServicioExperiencia
    {
        Task<PagedResult<Experiencia>> ListarAsync(string? limite);
        Task<PagedResult<Experiencia>> ListarPorDocenteAsync(int cedula, string? limite);
        Task<List<Experiencia>> CrearLoteAsync(int cedula, CrearExperienciasLotePeticion peticion);
        Task<Experiencia> ObtenerPorIdAsync(int id);
        Task<Experiencia> CrearAsync(Experiencia experiencia);
        Task<Experiencia> ReemplazarAsync(int id, Experiencia experiencia);
        Task<Experiencia> ActualizarParcialAsync(int id, Dictionary<string, object?> campos);
        Task EliminarAsync(int id);
    }
}
