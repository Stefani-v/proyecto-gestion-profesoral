using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Servicios
{
    public interface IServicioVinculacionDocente
    {
        Task<PagedResult<VinculacionDocente>> ListarAsync(string? limite);
        Task<VinculacionDocente> ObtenerAsync(int docente, int programa);
        Task<VinculacionDocente> CrearAsync(VinculacionDocente vinculacion);
        Task<VinculacionDocente> ReemplazarAsync(int docente, int programa, VinculacionDocente vinculacion);
        Task<VinculacionDocente> ActualizarParcialAsync(int docente, int programa, Dictionary<string, object?> campos);
        Task EliminarAsync(int docente, int programa);
    }
}
