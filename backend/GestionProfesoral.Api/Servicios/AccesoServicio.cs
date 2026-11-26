using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Servicios;

public class AccesoServicio : IAccesoServicio
{
    private readonly IAccesoRepositorio _repositorio;

    public AccesoServicio(IAccesoRepositorio repositorio) => _repositorio = repositorio;

    public Task<string> VerificarAsync(string username, string claveRuta)
        => _repositorio.VerificarAsync(username, claveRuta);

    public Task<YoRespuesta?> ObtenerYoAsync(string username)
        => _repositorio.ObtenerYoAsync(username);
}
