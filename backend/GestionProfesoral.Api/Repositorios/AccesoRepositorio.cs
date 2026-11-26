using System.Data;
using Dapper;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Repositorios;

// Pequeño DTO para leer la segunda grilla de sp_consultar_usuario.
public class RolYo
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
}

public class AccesoRepositorio : IAccesoRepositorio
{
    private readonly SqlConnectionFactory _fabrica;

    public AccesoRepositorio(SqlConnectionFactory fabrica) => _fabrica = fabrica;

    public async Task<string> VerificarAsync(string username, string claveRuta)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.ExecuteScalarAsync<string>(
            "sp_verificar_acceso_ruta",
            new { username, claveRuta },
            commandType: CommandType.StoredProcedure) ?? "desconocido";
    }

    public async Task<List<string>> ListarPermisosAsync(string username)
    {
        using var conexion = _fabrica.Crear();
        var filas = await conexion.QueryAsync<string>(
            "sp_listar_permisos_usuario",
            new { username },
            commandType: CommandType.StoredProcedure);
        return filas.ToList();
    }

    public async Task<YoRespuesta?> ObtenerYoAsync(string username)
    {
        using var conexion = _fabrica.Crear();
        var login = await conexion.QueryFirstOrDefaultAsync<UsuarioLogin>(
            "sp_buscar_usuario_para_login",
            new { username },
            commandType: CommandType.StoredProcedure);

        if (login is null || !login.Activo)
        {
            return null;
        }

        using var conexion2 = _fabrica.Crear();
        var grid = await conexion2.QueryMultipleAsync(
            "sp_consultar_usuario",
            new { id = login.Id },
            commandType: CommandType.StoredProcedure);

        // Primer result set: la fila del usuario (ya la tenemos del login).
        _ = await grid.ReadFirstOrDefaultAsync<object>();

        var roles = (await grid.ReadAsync<RolYo>()).Select(r => r.Nombre).ToList();
        var permisos = await ListarPermisosAsync(username);

        return new YoRespuesta
        {
            Usuario = new YoUsuario
            {
                Id = login.Id,
                Username = login.Username,
                Email = login.Email,
                NombreCompleto = login.NombreCompleto
            },
            Roles = roles,
            Permisos = permisos
        };
    }
}
