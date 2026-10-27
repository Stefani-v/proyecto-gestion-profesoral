using System.Data;
using Dapper;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

// Persistencia de `termino_clave` con DAPPER llamando a los
// procedimientos almacenados sp_* (CommandType.StoredProcedure).
public class TerminoRepositorio : IRepositorioTermino
{
    private readonly SqlConnectionFactory _fabrica;

    public TerminoRepositorio(SqlConnectionFactory fabrica)
    {
        _fabrica = fabrica;
    }

    public async Task<List<TerminoClave>> ObtenerTodosAsync(int limite)
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync(
            "sp_listar_termino_clave",
            new { limite },
            commandType: CommandType.StoredProcedure);

        // El SP devuelve dos resultados: el total global y la página.
        _ = await grid.ReadFirstOrDefaultAsync<int?>();
        var filas = await grid.ReadAsync<TerminoClave>();
        return filas.ToList();
    }

    public async Task<int> ContarActivasAsync()
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync(
            "sp_listar_termino_clave",
            new { limite = 1 },
            commandType: CommandType.StoredProcedure);

        return await grid.ReadFirstOrDefaultAsync<int?>() ?? 0;
    }

    public async Task<TerminoClave?> ObtenerPorTerminoAsync(string termino)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.QueryFirstOrDefaultAsync<TerminoClave>(
            "sp_consultar_termino_clave",
            new { termino },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> ExisteAsync(string termino)
    {
        // El 409 debe cubrir también los términos retirados (C3 / D-v1-11),
        // por eso no sirve sp_consultar_termino_clave (filtra activo = 1).
        // La v1 no tiene un SP de existencia: se mantiene esta consulta
        // parametrizada hasta que el equipo agregue sp_existe_termino_clave.
        using var conexion = _fabrica.Crear();
        var filas = await conexion.QueryAsync(
            "SELECT 1 FROM termino_clave WHERE termino = @termino",
            new { termino });
        return filas.Any();
    }

    public async Task<int> CrearAsync(TerminoClave termino)
    {
        using var conexion = _fabrica.Crear();
        var creado = await conexion.QueryFirstOrDefaultAsync<TerminoClave>(
            "sp_crear_termino_clave",
            new
            {
                termino = termino.Termino,
                termino_ingles = termino.TerminoIngles
            },
            commandType: CommandType.StoredProcedure);

        return creado is null ? 0 : 1;
    }

    public async Task<int> ReemplazarAsync(TerminoClave termino)
    {
        return await ActualizarAsync(termino);
    }

    public async Task<int> ActualizarParcialAsync(TerminoClave termino, IReadOnlyCollection<string> campos)
    {
        // El servicio ya fusionó el objeto completo (existente + cambios).
        if (campos.Count == 0) return 0;
        return await ActualizarAsync(termino);
    }

    private async Task<int> ActualizarAsync(TerminoClave termino)
    {
        using var conexion = _fabrica.Crear();
        var actualizado = await conexion.QueryFirstOrDefaultAsync<TerminoClave>(
            "sp_actualizar_termino_clave",
            new
            {
                termino = termino.Termino,
                termino_ingles = termino.TerminoIngles
            },
            commandType: CommandType.StoredProcedure);

        // Sin fila = no existía o estaba retirado → 404 en el servicio.
        return actualizado is null ? 0 : 1;
    }

    public async Task<int> RetirarAsync(string termino)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.ExecuteScalarAsync<int>(
            "sp_eliminar_termino_clave",
            new { termino },
            commandType: CommandType.StoredProcedure);
    }
}
