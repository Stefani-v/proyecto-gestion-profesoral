using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Servicios
{
    public interface IServicioInteresFuturo
    {
        Task<object> ListarAsync(int? limite);
        Task<InteresFuturo> CrearAsync(InteresFuturo interes);
        Task EliminarAsync(int docente, string terminoClave);
    }
}
