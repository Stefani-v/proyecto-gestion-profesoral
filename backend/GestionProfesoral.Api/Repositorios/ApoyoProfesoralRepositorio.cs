using System.Data;
using Dapper;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

// Persistencia de `apoyo_profesoral` mediante los procedimientos sp_*.
public class ApoyoProfesoralRepositorio : IApoyoProfesoralRepositorio
{
    private readonly SqlConnectionFactory _fabrica;

    public ApoyoProfesoralRepositorio(SqlConnectionFactory fabrica)
    {
        _fabrica = fabrica;
    }

    public async Task<List<ApoyoProfesoral>> ObtenerTodosAsync(int limite)
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync(
            "sp_listar_apoyo_profesoral",
            new { limite },
            commandType: CommandType.StoredProcedure);

        _ = await grid.ReadFirstOrDefaultAsync<int?>();
        var filas = await grid.ReadAsync<ApoyoProfesoral>();
        return filas.ToList();
    }

    public async Task<int> ContarActivosAsync()
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync(
            "sp_listar_apoyo_profesoral",
            new { limite = 1 },
            commandType: CommandType.StoredProcedure);

        return await grid.ReadFirstOrDefaultAsync<int?>() ?? 0;
    }

    public async Task<ApoyoProfesoral?> ObtenerPorIdAsync(int estudios)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.QueryFirstOrDefaultAsync<ApoyoProfesoral>(
            "sp_consultar_apoyo_profesoral",
            new { estudios },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> ExisteActivoAsync(int estudios)
    {
        return await ObtenerPorIdAsync(estudios) is not null;
    }

    public async Task<ResultadoCreacion<ApoyoProfesoral>> CrearAsync(ApoyoProfesoral apoyo)
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync(
            "sp_crear_apoyo_profesoral",
            new
            {
                estudios = apoyo.Estudios,
                con_apoyo = (byte)(apoyo.ConApoyo ? 1 : 0),
                institucion = apoyo.Institucion,
                tipo = apoyo.Tipo
            },
            commandType: CommandType.StoredProcedure);

        // Primer result set: "nueva", "reactivada" o "existente".
        string estado = await grid.ReadFirstOrDefaultAsync<string>() ?? "existente";

        if (estado == "existente")
        {
            return new ResultadoCreacion<ApoyoProfesoral>(estado, null);
        }

        var fila = await grid.ReadFirstOrDefaultAsync<ApoyoProfesoral>();
        return new ResultadoCreacion<ApoyoProfesoral>(estado, fila);
    }

    public async Task<int> ReemplazarAsync(ApoyoProfesoral apoyo)
    {
        return await ActualizarAsync(apoyo);
    }

    public async Task<int> ActualizarParcialAsync(
        ApoyoProfesoral apoyo, IReadOnlyCollection<string> campos)
    {
        if (campos.Count == 0) return 0;
        return await ActualizarAsync(apoyo);
    }

    private async Task<int> ActualizarAsync(ApoyoProfesoral apoyo)
    {
        using var conexion = _fabrica.Crear();
        var actualizado = await conexion.QueryFirstOrDefaultAsync<ApoyoProfesoral>(
            "sp_actualizar_apoyo_profesoral",
            new
            {
                estudios = apoyo.Estudios,
                con_apoyo = (byte)(apoyo.ConApoyo ? 1 : 0),
                institucion = apoyo.Institucion,
                tipo = apoyo.Tipo
            },
            commandType: CommandType.StoredProcedure);

        return actualizado is null ? 0 : 1;
    }

    public async Task<int> RetirarAsync(int estudios)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.ExecuteScalarAsync<int>(
            "sp_eliminar_apoyo_profesoral",
            new { estudios },
            commandType: CommandType.StoredProcedure);
    }
}
