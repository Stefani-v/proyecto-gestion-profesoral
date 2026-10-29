using System.Data;
using Dapper;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

// Persistencia de `area_conocimiento` con DAPPER llamando a los
// procedimientos almacenados sp_* (CommandType.StoredProcedure).
public class AreaRepositorio : IRepositorioArea
{
    private readonly SqlConnectionFactory _fabrica;

    public AreaRepositorio(SqlConnectionFactory fabrica)
    {
        _fabrica = fabrica;
    }

    public async Task<List<AreaConocimiento>> ObtenerTodosAsync(int limite)
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync(
            "sp_listar_area_conocimiento",
            new { limite },
            commandType: CommandType.StoredProcedure);

        // El SP devuelve dos resultados: el total global y la página.
        _ = await grid.ReadFirstOrDefaultAsync<int?>();
        var filas = await grid.ReadAsync<AreaConocimiento>();
        return filas.ToList();
    }

    public async Task<int> ContarActivasAsync()
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync(
            "sp_listar_area_conocimiento",
            new { limite = 1 },
            commandType: CommandType.StoredProcedure);

        return await grid.ReadFirstOrDefaultAsync<int?>() ?? 0;
    }

    public async Task<AreaConocimiento?> ObtenerPorIdAsync(string id)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.QueryFirstOrDefaultAsync<AreaConocimiento>(
            "sp_consultar_area_conocimiento",
            new { id },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> ExisteAsync(string id)
    {
        // El 409 debe cubrir también los ids retirados (C3 / D-v1-11), por eso
        // no sirve sp_consultar_area_conocimiento (filtra activo = 1).
        // La v1 no tiene un SP de existencia: se mantiene esta consulta
        // parametrizada hasta que el equipo agregue sp_existe_area_conocimiento.
        using var conexion = _fabrica.Crear();
        var filas = await conexion.QueryAsync(
            "SELECT 1 FROM area_conocimiento WHERE id = @id",
            new { id });
        return filas.Any();
    }

    public async Task<int> CrearAsync(AreaConocimiento area)
    {
        using var conexion = _fabrica.Crear();
        var creada = await conexion.QueryFirstOrDefaultAsync<AreaConocimiento>(
            "sp_crear_area_conocimiento",
            new
            {
                id = area.Id,
                gran_area = area.GranArea,
                area = area.Area,
                disciplina = area.Disciplina
            },
            commandType: CommandType.StoredProcedure);

        return creada is null ? 0 : 1;
    }

    public async Task<int> ReemplazarAsync(AreaConocimiento area)
    {
        return await ActualizarAsync(area);
    }

    public async Task<int> ActualizarParcialAsync(AreaConocimiento area, IReadOnlyCollection<string> campos)
    {
        // El servicio ya fusionó el objeto completo (existente + cambios).
        if (campos.Count == 0) return 0;
        return await ActualizarAsync(area);
    }

    private async Task<int> ActualizarAsync(AreaConocimiento area)
    {
        using var conexion = _fabrica.Crear();
        var actualizada = await conexion.QueryFirstOrDefaultAsync<AreaConocimiento>(
            "sp_actualizar_area_conocimiento",
            new
            {
                id = area.Id,
                gran_area = area.GranArea,
                area = area.Area,
                disciplina = area.Disciplina
            },
            commandType: CommandType.StoredProcedure);

        // Sin fila = no existía o estaba retirada → 404 en el servicio.
        return actualizada is null ? 0 : 1;
    }

    public async Task<int> RetirarAsync(string id)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.ExecuteScalarAsync<int>(
            "sp_eliminar_area_conocimiento",
            new { id },
            commandType: CommandType.StoredProcedure);
    }
}
