using System.Data;
using Dapper;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

// Persistencia de `estudios_realizados` llamando a los procedimientos
// almacenados sp_* (CommandType.StoredProcedure). Aquí no hay SQL de negocio:
// solo se arman los parámetros que exige cada procedimiento.
public class EstudioRealizadoRepositorio : IEstudioRealizadoRepositorio
{
    private readonly SqlConnectionFactory _fabrica;

    public EstudioRealizadoRepositorio(SqlConnectionFactory fabrica)
    {
        _fabrica = fabrica;
    }

    public async Task<List<EstudioRealizado>> ObtenerTodosAsync(int limite, int? docente = null)
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync(
            "sp_listar_estudios_realizados",
            new { limite, docente },
            commandType: CommandType.StoredProcedure);

        // Dos resultados: el total global y la página.
        _ = await grid.ReadFirstOrDefaultAsync<int?>();
        var filas = await grid.ReadAsync<EstudioRealizado>();
        return filas.ToList();
    }

    public async Task<int> ContarActivosAsync(int? docente = null)
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync(
            "sp_listar_estudios_realizados",
            new { limite = 1, docente },
            commandType: CommandType.StoredProcedure);

        return await grid.ReadFirstOrDefaultAsync<int?>() ?? 0;
    }

    public async Task<EstudioRealizado?> ObtenerPorIdAsync(int id)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.QueryFirstOrDefaultAsync<EstudioRealizado>(
            "sp_consultar_estudios_realizados",
            new { id },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> ExisteActivoAsync(int id)
    {
        // sp_consultar_estudios_realizados ya filtra activo = 1.
        return await ObtenerPorIdAsync(id) is not null;
    }

    public async Task<int> CrearAsync(EstudioRealizado estudio)
    {
        using var conexion = _fabrica.Crear();
        var creado = await conexion.QueryFirstOrDefaultAsync<EstudioRealizado>(
            "sp_crear_estudios_realizados",
            Parametros(estudio),
            commandType: CommandType.StoredProcedure);

        return creado?.Id ?? 0;
    }

    public async Task<List<EstudioRealizado>> CrearLoteAsync(
        int docente, IReadOnlyList<EstudioRealizado> estudios)
    {
        using var conexion = _fabrica.Crear();
        await conexion.OpenAsync();                       // la transacción exige conexión abierta
        using var transaccion = conexion.BeginTransaction();

        try
        {
            var creados = new List<EstudioRealizado>(estudios.Count);

            foreach (EstudioRealizado estudio in estudios)
            {
                estudio.Docente = docente;                // manda la URL, no el body

                var fila = await conexion.QueryFirstOrDefaultAsync<EstudioRealizado>(
                    "sp_crear_estudios_realizados",
                    Parametros(estudio),
                    transaccion,
                    commandType: CommandType.StoredProcedure);

                if (fila is not null)
                {
                    creados.Add(fila);
                }
            }

            transaccion.Commit();
            return creados;
        }
        catch
        {
            // Una fila inválida (o un error del motor) deshace todo el lote.
            transaccion.Rollback();
            throw;
        }
    }

    public async Task<int> ReemplazarAsync(EstudioRealizado estudio)
    {
        return await ActualizarAsync(estudio);
    }

    public async Task<int> ActualizarParcialAsync(
        EstudioRealizado estudio, IReadOnlyCollection<string> campos)
    {
        // El servicio ya fusionó el objeto completo (existente + cambios).
        if (campos.Count == 0) return 0;
        return await ActualizarAsync(estudio);
    }

    private async Task<int> ActualizarAsync(EstudioRealizado estudio)
    {
        using var conexion = _fabrica.Crear();
        var actualizado = await conexion.QueryFirstOrDefaultAsync<EstudioRealizado>(
            "sp_actualizar_estudios_realizados",
            ParametrosActualizar(estudio),
            commandType: CommandType.StoredProcedure);

        // Sin fila = no existía o estaba retirado → 404 en el servicio.
        return actualizado is null ? 0 : 1;
    }

    public async Task<int> RetirarAsync(int id)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.ExecuteScalarAsync<int>(
            "sp_eliminar_estudios_realizados",
            new { id },
            commandType: CommandType.StoredProcedure);
    }

    // Parámetros EXACTOS del SP de creación. `ins_acreditada` viaja como
    // TINYINT (0/1), no como BIT, para no depender de una conversión implícita.
    private static object Parametros(EstudioRealizado estudio)
    {
        return new
        {
            titulo = estudio.Titulo,
            universidad = estudio.Universidad,
            fecha = estudio.Fecha,
            tipo = estudio.Tipo,
            ciudad = estudio.Ciudad,
            docente = estudio.Docente,
            ins_acreditada = (byte)(estudio.InsAcreditada ? 1 : 0),
            metodologia = estudio.Metodologia,
            perfil_egresado = estudio.PerfilEgresado,
            pais = estudio.Pais
        };
    }

    // Igual que el anterior + `id`: es el único parámetro extra del SP de
    // actualización (el procedure no declara @id en el de creación).
    private static object ParametrosActualizar(EstudioRealizado estudio)
    {
        return new
        {
            id = estudio.Id,
            titulo = estudio.Titulo,
            universidad = estudio.Universidad,
            fecha = estudio.Fecha,
            tipo = estudio.Tipo,
            ciudad = estudio.Ciudad,
            docente = estudio.Docente,
            ins_acreditada = (byte)(estudio.InsAcreditada ? 1 : 0),
            metodologia = estudio.Metodologia,
            perfil_egresado = estudio.PerfilEgresado,
            pais = estudio.Pais
        };
    }
}
