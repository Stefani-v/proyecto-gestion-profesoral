using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;

namespace GestionProfesoral.Api.Servicios;

public interface IUsuarioServicio
{
    Task<PagedResult<UsuarioListItem>> ListarAsync(string? limiteEnTexto);
    Task<UsuarioDetalle> ObtenerPorIdAsync(int id);
    Task<UsuarioDetalle> CrearAsync(CrearUsuarioPeticion peticion);
    Task<UsuarioDetalle> ReemplazarAsync(int id, ReemplazarUsuarioPeticion peticion);
    Task<UsuarioDetalle> ActualizarParcialAsync(int id, ActualizarUsuarioParcialPeticion peticion);
    Task RetirarAsync(int id, string usernameActual);
    Task CambiarPasswordAsync(int id, CambiarPasswordPeticion peticion);
    Task<bool> AsignarRolAsync(int usuarioId, int rolId);
    Task RetirarRolAsync(int usuarioId, int rolId);
}
