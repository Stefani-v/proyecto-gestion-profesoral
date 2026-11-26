using System.Data;
using Dapper;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

public class AutenticacionRepositorio : IAutenticacionRepositorio
{
    private readonly SqlConnectionFactory _fabrica;

    public AutenticacionRepositorio(SqlConnectionFactory fabrica) => _fabrica = fabrica;

    public async Task<UsuarioLogin?> BuscarParaLoginAsync(string username)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.QueryFirstOrDefaultAsync<UsuarioLogin>(
            "sp_buscar_usuario_para_login",
            new { username },
            commandType: CommandType.StoredProcedure);
    }
}
