using System.Data;
using Dapper;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

// Persistencia de `beca` mediante los procedimientos sp_*.
public class BecaRepositorio : IBecaRepositorio
{
    private readonly SqlConnectionFactory _fabrica;

    public BecaRepositorio(SqlConnectionFactory fabrica)
    {
        _fabrica = fabrica;
    }

    public async Task<List<Beca>> ObtenerTodosAsync(int limite)
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync(
            "sp_listar_beca",
            new { limite },
            commandType: CommandType.StoredProcedure);

        _ = await grid.ReadFirstOrDefaultAsync<int?>();
        var filas = await grid.ReadAsync<Beca>();
        return filas.ToList();
    }

    public async Task<int> ContarActivosAsync()
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync(
            "sp_listar_beca",
            new { limite = 1 },
            commandType: CommandType.StoredProcedure);

        return await grid.ReadFirstOrDefaultAsync<int?>() ?? 0;
    }

    public async Task<Beca?> ObtenerPorIdAsync(int estudios)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.QueryFirstOrDefaultAsync<Beca>(
            "sp_consultar_beca",
            new { estudios },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> ExisteActivoAsync(int estudios)
    {
        return await ObtenerPorIdAsync(estudios) is not null;
    }

    public async Task<ResultadoCreacion<Beca>> CrearAsync(Beca beca)
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync(
            "sp_crear_beca",
            Parametros(beca),
            commandType: CommandType.StoredProcedure);

        string estado = await grid.ReadFirstOrDefaultAsync<string>() ?? "existente";

        if (estado == "existente")
        {
            return new ResultadoCreacion<Beca>(estado, null);
        }

        var fila = await grid.ReadFirstOrDefaultAsync<Beca>();
        return new ResultadoCreacion<Beca>(estado, fila);
    }

    public async Task<int> ReemplazarAsync(Beca beca)
    {
        return await ActualizarAsync(beca);
    }

    public async Task<int> ActualizarParcialAsync(Beca beca, IReadOnlyCollection<string> campos)
    {
        if (campos.Count == 0) return 0;
        return await ActualizarAsync(beca);
    }

    private async Task<int> ActualizarAsync(Beca beca)
    {
        using var conexion = _fabrica.Crear();
        var actualizada = await conexion.QueryFirstOrDefaultAsync<Beca>(
            "sp_actualizar_beca",
            Parametros(beca),
            commandType: CommandType.StoredProcedure);

        return actualizada is null ? 0 : 1;
    }

    public async Task<int> RetirarAsync(int estudios)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.ExecuteScalarAsync<int>(
            "sp_eliminar_beca",
            new { estudios },
            commandType: CommandType.StoredProcedure);
    }

    private static object Parametros(Beca beca)
    {
        return new
        {
            estudios = beca.Estudios,
            tipo = beca.Tipo,
            institucion = beca.Institucion,
            fecha_inicio = beca.FechaInicio,
            fecha_fin = beca.FechaFin
        };
    }
}
