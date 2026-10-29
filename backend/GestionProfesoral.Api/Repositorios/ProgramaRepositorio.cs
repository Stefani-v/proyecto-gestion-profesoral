using System.Data;
using Dapper;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

// Persistencia de `programa` con DAPPER llamando a los procedimientos
// almacenados sp_* (CommandType.StoredProcedure). El repositorio no escribe
// SQL de negocio: solo arma los parámetros que exige cada procedimiento.
public class ProgramaRepositorio : IRepositorioPrograma
{
    private readonly SqlConnectionFactory _fabrica;

    public ProgramaRepositorio(SqlConnectionFactory fabrica)
    {
        _fabrica = fabrica;
    }

    public async Task<List<Programa>> ObtenerTodosAsync(int limite)
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync(
            "sp_listar_programa",
            new { limite },
            commandType: CommandType.StoredProcedure);

        // El SP devuelve dos resultados: el total global y la página.
        _ = await grid.ReadFirstOrDefaultAsync<int?>();
        var filas = await grid.ReadAsync<Programa>();
        return filas.ToList();
    }

    public async Task<int> ContarActivosAsync()
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync(
            "sp_listar_programa",
            new { limite = 1 },
            commandType: CommandType.StoredProcedure);

        return await grid.ReadFirstOrDefaultAsync<int?>() ?? 0;
    }

    public async Task<Programa?> ObtenerPorIdAsync(int id)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.QueryFirstOrDefaultAsync<Programa>(
            "sp_consultar_programa",
            new { id },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> CrearAsync(Programa programa)
    {
        using var conexion = _fabrica.Crear();
        var creado = await conexion.QueryFirstOrDefaultAsync<Programa>(
            "sp_crear_programa",
            new
            {
                nombre = programa.Nombre,
                tipo = programa.Tipo,
                nivel = programa.Nivel,
                fecha_inicio = programa.FechaInicio,
                fecha_cierre = programa.FechaCierre,
                cohortes = programa.Cohortes,
                graduados = programa.Graduados,
                ciudad = programa.Ciudad,
                facultad = programa.Facultad
            },
            commandType: CommandType.StoredProcedure);

        // sp_crear_programa devuelve la fila creada; su id lo asigna la base.
        return creado?.Id ?? 0;
    }

    public async Task<int> ReemplazarAsync(Programa programa)
    {
        return await ActualizarAsync(programa);
    }

    public async Task<int> ActualizarParcialAsync(Programa programa, IReadOnlyCollection<string> campos)
    {
        // El servicio ya fusionó el objeto completo (existente + cambios).
        if (campos.Count == 0) return 0;
        return await ActualizarAsync(programa);
    }

    private async Task<int> ActualizarAsync(Programa programa)
    {
        using var conexion = _fabrica.Crear();
        var actualizado = await conexion.QueryFirstOrDefaultAsync<Programa>(
            "sp_actualizar_programa",
            new
            {
                id = programa.Id,
                nombre = programa.Nombre,
                tipo = programa.Tipo,
                nivel = programa.Nivel,
                fecha_inicio = programa.FechaInicio,
                fecha_cierre = programa.FechaCierre,
                cohortes = programa.Cohortes,
                graduados = programa.Graduados,
                ciudad = programa.Ciudad,
                facultad = programa.Facultad
            },
            commandType: CommandType.StoredProcedure);

        // Sin fila = no existía o estaba retirado → 404 en el servicio.
        return actualizado is null ? 0 : 1;
    }

    public async Task<int> RetirarAsync(int id)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.ExecuteScalarAsync<int>(
            "sp_eliminar_programa",
            new { id },
            commandType: CommandType.StoredProcedure);
    }
}
