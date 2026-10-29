using System.Data;
using Dapper;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

// Persistencia de `estudio_ac` mediante los procedimientos sp_*.
public class EstudioAcRepositorio : IEstudioAcRepositorio
{
    private readonly SqlConnectionFactory _fabrica;

    public EstudioAcRepositorio(SqlConnectionFactory fabrica)
    {
        _fabrica = fabrica;
    }

    public async Task<List<EstudioAc>> ObtenerTodosAsync(int limite, int? estudio = null)
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync(
            "sp_listar_estudio_ac",
            new { limite, estudio },
            commandType: CommandType.StoredProcedure);

        _ = await grid.ReadFirstOrDefaultAsync<int?>();
        var filas = await grid.ReadAsync<EstudioAc>();
        return filas.ToList();
    }

    public async Task<int> ContarActivosAsync(int? estudio = null)
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync(
            "sp_listar_estudio_ac",
            new { limite = 1, estudio },
            commandType: CommandType.StoredProcedure);

        return await grid.ReadFirstOrDefaultAsync<int?>() ?? 0;
    }

    public async Task<EstudioAc?> ObtenerPorClaveAsync(int estudio, string areaConocimiento)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.QueryFirstOrDefaultAsync<EstudioAc>(
            "sp_consultar_estudio_ac",
            new { estudio, area_conocimiento = areaConocimiento },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> ExisteActivoAsync(int estudio)
    {
        // Aprovecha el filtro @estudio del listado; el total evita traer filas.
        return await ContarActivosAsync(estudio) > 0;
    }

    public async Task<bool> ExisteAreaActivaAsync(string areaConocimiento)
    {
        using var conexion = _fabrica.Crear();
        var area = await conexion.QueryFirstOrDefaultAsync<AreaConocimiento>(
            "sp_consultar_area_conocimiento",
            new { id = areaConocimiento },
            commandType: CommandType.StoredProcedure);

        return area is not null;
    }

    public async Task<ResultadoCreacion<EstudioAc>> CrearAsync(EstudioAc estudioAc)
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync(
            "sp_crear_estudio_ac",
            new
            {
                estudio = estudioAc.Estudio,
                area_conocimiento = estudioAc.AreaConocimiento
            },
            commandType: CommandType.StoredProcedure);

        string estado = await grid.ReadFirstOrDefaultAsync<string>() ?? "existente";

        if (estado == "existente")
        {
            return new ResultadoCreacion<EstudioAc>(estado, null);
        }

        var fila = await grid.ReadFirstOrDefaultAsync<EstudioAc>();
        return new ResultadoCreacion<EstudioAc>(estado, fila);
    }

    public async Task<int> RetirarAsync(int estudio, string areaConocimiento)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.ExecuteScalarAsync<int>(
            "sp_eliminar_estudio_ac",
            new { estudio, area_conocimiento = areaConocimiento },
            commandType: CommandType.StoredProcedure);
    }
}
