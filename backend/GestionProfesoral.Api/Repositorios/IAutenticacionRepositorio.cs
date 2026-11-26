using System.Data;
using Dapper;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Repositorios;

public interface IAutenticacionRepositorio
{
    Task<UsuarioLogin?> BuscarParaLoginAsync(string username);
}
