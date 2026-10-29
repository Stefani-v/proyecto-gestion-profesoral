using System.Data;
using Dapper;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

// Persistencia de `linea_investigacion` con DAPPER llamando a los
// procedimientos almacenados sp_* (CommandType.StoredProcedure).
public class LineaRepositorio : IRepositorioLinea
{
    private readonly SqlConnectionFactory _fabrica;

    public LineaRepositorio(SqlConnectionFactory fabrica)
    {
        _fabrica = fabrica;
    }

    public async Task<List<LineaInvestigacion>> ObtenerTodosAsync(int limite)
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync(
            "sp_listar_linea_investigacion",
            new { limite },
            commandType: CommandType.StoredProcedure);

        // El SP devuelve dos resultados: el total global y la página.
        _ = await grid.ReadFirstOrDefaultAsync<int?>();
        var filas = await grid.ReadAsync<LineaInvestigacion>();
        return filas.ToList();
    }

    public async Task<int> ContarActivosAsync()
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync(
            "sp_listar_linea_investigacion",
            new { limite = 1 },
            commandType: CommandType.StoredProcedure);

        return await grid.ReadFirstOrDefaultAsync<int?>() ?? 0;
    }

    public async Task<LineaInvestigacion?> ObtenerPorIdAsync(int id)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.QueryFirstOrDefaultAsync<LineaInvestigacion>(
            "sp_consultar_linea_investigacion",
            new { id },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> CrearAsync(LineaInvestigacion linea)
    {
        using var conexion = _fabrica.Crear();
        var creada = await conexion.QueryFirstOrDefaultAsync<LineaInvestigacion>(
            "sp_crear_linea_investigacion",
            new
            {
                nombre = linea.Nombre,
                descripcion = linea.Descripcion
            },
            commandType: CommandType.StoredProcedure);

        // sp_crear_linea_investigacion devuelve la fila creada; su id lo asigna la base.
        return creada?.Id ?? 0;
    }

    public async Task<int> ReemplazarAsync(LineaInvestigacion linea)
    {
        return await ActualizarAsync(linea);
    }

    public async Task<int> ActualizarParcialAsync(LineaInvestigacion linea, IReadOnlyCollection<string> campos)
    {
        // El servicio ya fusionó el objeto completo (existente + cambios).
        if (campos.Count == 0) return 0;
        return await ActualizarAsync(linea);
    }

    private async Task<int> ActualizarAsync(LineaInvestigacion linea)
    {
        using var conexion = _fabrica.Crear();
        var actualizada = await conexion.QueryFirstOrDefaultAsync<LineaInvestigacion>(
            "sp_actualizar_linea_investigacion",
            new
            {
                id = linea.Id,
                nombre = linea.Nombre,
                descripcion = linea.Descripcion
            },
            commandType: CommandType.StoredProcedure);

        // Sin fila = no existía o estaba retirada → 404 en el servicio.
        return actualizada is null ? 0 : 1;
    }

    public async Task<int> RetirarAsync(int id)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.ExecuteScalarAsync<int>(
            "sp_eliminar_linea_investigacion",
            new { id },
            commandType: CommandType.StoredProcedure);
    }
}
