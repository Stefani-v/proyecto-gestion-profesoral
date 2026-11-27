using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Servicios
{
    public interface IServicioInteresFuturo
    {
        Task<PagedResult<InteresFuturo>> ListarAsync(string? limite);
        Task<InteresFuturo> ConsultarAsync(int docente, string terminoClave);
        Task<InteresFuturo> CrearAsync(InteresFuturo interes);
        Task EliminarAsync(int docente, string terminoClave);
    }
}
