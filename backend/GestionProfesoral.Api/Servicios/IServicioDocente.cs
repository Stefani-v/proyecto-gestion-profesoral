using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Servicios
{
    public interface IServicioDocente
    {
        Task<PagedResult<Docente>> ListarAsync(string? limite);
        Task<DocenteDetalle> ObtenerPorCedulaAsync(int cedula);
        Task<Docente> CrearAsync(Docente docente);
        Task<Docente> ReemplazarAsync(int cedula, Docente docente);
        Task<Docente> ActualizarParcialAsync(int cedula, Dictionary<string, object?> campos);
        Task EliminarAsync(int cedula);
    }
}
