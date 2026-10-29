using System.Data;
using Dapper;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

// Persistencia de `red` con DAPPER llamando a los procedimientos
// almacenados sp_* (CommandType.StoredProcedure).
public class RedRepositorio : IRepositorioRed
{
    private readonly SqlConnectionFactory _fabrica;

    public RedRepositorio(SqlConnectionFactory fabrica)
    {
        _fabrica = fabrica;
    }

    public async Task<List<Red>> ObtenerTodosAsync(int limite)
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync(
            "sp_listar_red",
            new { limite },
            commandType: CommandType.StoredProcedure);

        // El SP devuelve dos resultados: el total global y la página.
        _ = await grid.ReadFirstOrDefaultAsync<int?>();
        var filas = await grid.ReadAsync<Red>();
        return filas.ToList();
    }

    public async Task<int> ContarActivosAsync()
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync(
            "sp_listar_red",
            new { limite = 1 },
            commandType: CommandType.StoredProcedure);

        return await grid.ReadFirstOrDefaultAsync<int?>() ?? 0;
    }

    public async Task<Red?> ObtenerPorIdrAsync(int idr)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.QueryFirstOrDefaultAsync<Red>(
            "sp_consultar_red",
            new { idr },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> CrearAsync(Red red)
    {
        using var conexion = _fabrica.Crear();
        var creada = await conexion.QueryFirstOrDefaultAsync<Red>(
            "sp_crear_red",
            new
            {
                nombre = red.Nombre,
                url = red.Url,
                pais = red.Pais
            },
            commandType: CommandType.StoredProcedure);

        // sp_crear_red devuelve la fila creada; su idr lo asigna la base.
        return creada?.Idr ?? 0;
    }

    public async Task<int> ReemplazarAsync(Red red)
    {
        return await ActualizarAsync(red);
    }

    public async Task<int> ActualizarParcialAsync(Red red, IReadOnlyCollection<string> campos)
    {
        // El servicio ya fusionó el objeto completo (existente + cambios).
        if (campos.Count == 0) return 0;
        return await ActualizarAsync(red);
    }

    private async Task<int> ActualizarAsync(Red red)
    {
        using var conexion = _fabrica.Crear();
        var actualizada = await conexion.QueryFirstOrDefaultAsync<Red>(
            "sp_actualizar_red",
            new
            {
                idr = red.Idr,
                nombre = red.Nombre,
                url = red.Url,
                pais = red.Pais
            },
            commandType: CommandType.StoredProcedure);

        // Sin fila = no existía o estaba retirada → 404 en el servicio.
        return actualizada is null ? 0 : 1;
    }

    public async Task<int> RetirarAsync(int idr)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.ExecuteScalarAsync<int>(
            "sp_eliminar_red",
            new { idr },
            commandType: CommandType.StoredProcedure);
    }
}
