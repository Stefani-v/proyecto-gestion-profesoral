using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Servicios
{
    public interface IOpcionesServicio
    {
        // Devuelve null si el recurso no está soportado. Una lista vacía es
        // válida y el controlador la traduce a 204.
        Task<List<Opcion>?> ObtenerAsync(string recurso);
    }
}
