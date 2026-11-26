using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Servicios;

public interface IAutenticacionServicio
{
    Task<LoginRespuesta> IniciarSesionAsync(LoginPeticion peticion);
}
