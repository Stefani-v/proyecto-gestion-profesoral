using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Servicios
{
    public interface IServicioExperiencia
    {
        Task<object> ListarAsync(int? limite);
        Task<Experiencia> ObtenerPorIdAsync(int id);
        Task<Experiencia> CrearAsync(Experiencia experiencia);
        Task<Experiencia> ReemplazarAsync(int id, Experiencia experiencia);
        Task<Experiencia> ActualizarParcialAsync(int id, Dictionary<string, object?> campos);
        Task EliminarAsync(int id);
    }
}
