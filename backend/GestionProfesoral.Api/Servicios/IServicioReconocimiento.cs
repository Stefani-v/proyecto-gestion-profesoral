using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;

namespace GestionProfesoral.Api.Servicios
{
    public interface IServicioReconocimiento
    {
        Task<PagedResult<Reconocimiento>> ListarAsync(string? limite);
        Task<PagedResult<Reconocimiento>> ListarPorDocenteAsync(int cedula, string? limite);
        Task<List<Reconocimiento>> CrearLoteAsync(int cedula, CrearReconocimientosLotePeticion peticion);
        Task<Reconocimiento> ObtenerPorIdAsync(int id);
        Task<Reconocimiento> CrearAsync(Reconocimiento reconocimiento);
        Task<Reconocimiento> ReemplazarAsync(int id, Reconocimiento reconocimiento);
        Task<Reconocimiento> ActualizarParcialAsync(int id, Dictionary<string, object?> campos);
        Task EliminarAsync(int id);
    }
}
