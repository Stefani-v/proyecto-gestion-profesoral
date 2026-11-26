using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Servicios;

public interface ITokenServicio
{
    LoginToken Generar(int idUsuario, string username);
}
