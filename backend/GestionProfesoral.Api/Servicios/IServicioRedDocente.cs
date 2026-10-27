using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Servicios
{
    public interface IServicioRedDocente
    {
        Task<object> ListarAsync(int? limite);
        Task<RedDocente> ObtenerAsync(int red, int docente);
        Task<RedDocente> CrearAsync(RedDocente redDocente);
        Task<RedDocente> ReemplazarAsync(int red, int docente, RedDocente redDocente);
        Task<RedDocente> ActualizarParcialAsync(int red, int docente, Dictionary<string, object?> campos);
        Task EliminarAsync(int red, int docente);
    }
}
