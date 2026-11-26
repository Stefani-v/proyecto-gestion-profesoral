using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Servicios;

public interface IAccesoServicio
{
    Task<string> VerificarAsync(string username, string claveRuta);
    Task<YoRespuesta?> ObtenerYoAsync(string username);
}
