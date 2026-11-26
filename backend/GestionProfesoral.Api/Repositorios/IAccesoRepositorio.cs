using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

public interface IAccesoRepositorio
{
    Task<string> VerificarAsync(string username, string claveRuta);
    Task<List<string>> ListarPermisosAsync(string username);
    Task<YoRespuesta?> ObtenerYoAsync(string username);
}
