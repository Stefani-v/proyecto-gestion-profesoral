using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Servicios
{
    public interface IServicioReconocimiento
    {
        Task<object> ListarAsync(int? limite);
        Task<Reconocimiento> ObtenerPorIdAsync(int id);
        Task<Reconocimiento> CrearAsync(Reconocimiento reconocimiento);
        Task<Reconocimiento> ReemplazarAsync(int id, Reconocimiento reconocimiento);
        Task<Reconocimiento> ActualizarParcialAsync(int id, Dictionary<string, object?> campos);
        Task EliminarAsync(int id);
    }
}
