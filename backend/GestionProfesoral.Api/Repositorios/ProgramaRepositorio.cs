using Dapper;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

// Persistencia de `programa` con DAPPER y SQL ESCRITO A MANO (Artículo 2):
// no hay Entity Framework ni nada que genere las consultas por nosotros —
// si una consulta existe, está aquí, visible, y sus valores van con @parametro.
//
// D-v1-2 / D-v1-12: el patrón común ("abrir conexión + ejecutar Dapper +
// mapear el resultado") vive en los métodos PROTEGIDOS de abajo. Cada
// operación pública solo escribe SU SQL; el abrir la conexión no se repite
// método a método, así que hay un solo lugar que conoce la fábrica.
public class ProgramaRepositorio : IRepositorioPrograma
{
    // La fábrica de conexiones llega por inyección de dependencias: la cadena
    // de conexión vive en la variable de entorno, jamás en este archivo (§5).
    private readonly SqlConnectionFactory _fabrica;

    public ProgramaRepositorio(SqlConnectionFactory fabrica)
    {
        _fabrica = fabrica;
    }

    // Las columnas snake_case (fecha_inicio) se ALIASAN a PascalCase
    // (fecha_inicio AS FechaInicio): Dapper empareja por nombre de propiedad,
    // y el alias es lo que hace que "FechaInicio" en C# encuentre su columna.
    // Los demás nombres (id, nombre, tipo…) ya coinciden con las propiedades.
    private const string Columnas = @"
            id,
            nombre,
            tipo,
            nivel,
            fecha_inicio  AS FechaInicio,
            fecha_cierre  AS FechaCierre,
            cohortes,
            graduados,
            ciudad,
            facultad,
            activo";

    // ==================================================================
    // MÉTODOS PROTEGIDOS — el patrón común de D-v1-2 / D-v1-12
    // Abren su propia conexión, ejecutan con Dapper y devuelven el resultado.
    // Las operaciones públicas solo aportan el SQL; el resto ya está aquí.
    // `using` = la conexión se cierra sola, pase lo que pase.
    // ==================================================================

    // Listado: fila → objeto, todas las coincidencias.
    protected async Task<List<T>> EjecutarQueryAsync<T>(string sql, object? parametros = null)
    {
        using var conexion = _fabrica.Crear();                          // su propia conexión
        IEnumerable<T> filas = await conexion.QueryAsync<T>(sql, parametros);
        return filas.ToList();
    }

    // Una sola fila, o null si no hay (→ 404 en el servicio).
    protected async Task<T?> EjecutarPrimeroAsync<T>(string sql, object? parametros = null)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.QueryFirstOrDefaultAsync<T?>(sql, parametros);
    }

    // Un valor único: COUNT(*), SCOPE_IDENTITY()…
    protected async Task<T> EjecutarEscalarAsync<T>(string sql, object? parametros = null)
    {
        using var conexion = _fabrica.Crear();
        return (await conexion.ExecuteScalarAsync<T>(sql, parametros))!;
    }

    // UPDATE / INSERT sin valor de retorno: devuelve las filas afectadas.
    protected async Task<int> EjecutarUpdateAsync(string sql, object? parametros = null)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.ExecuteAsync(sql, parametros);
    }

    // ------------------------------------------------------------------
    // Listado paginado — SOLO activos (Artículo 4: los inactivos no se listan)
    // ------------------------------------------------------------------
    public async Task<List<Programa>> ObtenerTodosAsync(int limite)
    {
        // TOP (@limite) también se parametriza: el límite llega como @limite,
        // no se pega al texto. ORDER BY id hace estable la página.
        const string sql = $@"
            SELECT TOP (@limite)
            {Columnas}
            FROM   programa
            WHERE  activo = 1
            ORDER  BY id;";

        return await EjecutarQueryAsync<Programa>(sql, new { limite });
    }

    // ------------------------------------------------------------------
    // Total GLOBAL de activos — sin TOP, sin límite (C6)
    // ------------------------------------------------------------------
    public async Task<int> ContarActivosAsync()
    {
        // COUNT(*) sobre la tabla activa completa: el "total" del sobre.
        const string sql = @"
            SELECT COUNT(*)
            FROM   programa
            WHERE  activo = 1;";

        return await EjecutarEscalarAsync<int>(sql);
    }

    // ------------------------------------------------------------------
    // Consulta por id — null si no existe o está retirado (→ 404 en el servicio)
    // ------------------------------------------------------------------
    public async Task<Programa?> ObtenerPorIdAsync(int id)
    {
        // activo = 1 en el WHERE: un retirado responde "no encontrado" desde
        // afuera aunque la fila siga en la base (C1 / Artículo 4).
        const string sql = $@"
            SELECT {Columnas}
            FROM   programa
            WHERE  id = @id
              AND  activo = 1;";

        return await EjecutarPrimeroAsync<Programa>(sql, new { id });
    }

    // ------------------------------------------------------------------
    // Crear — INSERT y el id que asignó el sistema (IDENTITY / C2)
    // ------------------------------------------------------------------
    public async Task<int> CrearAsync(Programa programa)
    {
        // Dos sentencias en el mismo lote: INSERT + SCOPE_IDENTITY() devuelve
        // el id recién creado de ESTA conexión (no el de otro hilo).
        // activo = 1 se escribe fijo: el cliente no puede crear algo inactivo.
        const string sql = @"
            INSERT INTO programa
                (nombre, tipo, nivel, fecha_inicio, fecha_cierre,
                 cohortes, graduados, ciudad, facultad, activo)
            VALUES
                (@Nombre, @Tipo, @Nivel, @FechaInicio, @FechaCierre,
                 @Cohortes, @Graduados, @Ciudad, @Facultad, 1);

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        // Dapper toma cada propiedad del objeto como @parametro (Nombre → @Nombre).
        return await EjecutarEscalarAsync<int>(sql, programa);
    }

    // ------------------------------------------------------------------
    // PUT — reemplazo COMPLETO: todas las columnas de negocio
    // ------------------------------------------------------------------
    public async Task<int> ReemplazarAsync(Programa programa)
    {
        // Escribe TODOS los campos (eso es lo que hace "completo" un PUT).
        // activo NO se toca aquí: el estado lógico solo lo mueve RetirarAsync.
        // Devuelve las filas afectadas: 0 → no existía/retirado → 404.
        const string sql = @"
            UPDATE programa
            SET    nombre      = @Nombre,
                   tipo        = @Tipo,
                   nivel       = @Nivel,
                   fecha_inicio = @FechaInicio,
                   fecha_cierre = @FechaCierre,
                   cohortes    = @Cohortes,
                   graduados   = @Graduados,
                   ciudad      = @Ciudad,
                   facultad    = @Facultad
            WHERE  id = @Id
              AND  activo = 1;";

        return await EjecutarUpdateAsync(sql, programa);
    }

    // ------------------------------------------------------------------
    // PATCH — solo las columnas que el servicio pidió tocar
    // ------------------------------------------------------------------
    public async Task<int> ActualizarParcialAsync(Programa programa, IReadOnlyCollection<string> campos)
    {
        if (campos.Count == 0)
        {
            return 0;   // nada que actualizar (el servicio ya lo evita antes)
        }

        // Mapa cerrado: el nombre interno del campo → su cláusula SQL.
        // SOLO entran columnas de esta lista, así que el texto del SET se arma
        // con valores FIJOS de este diccionario — nunca con lo que llegó del
        // cliente. Los VALORES van aparte, como @parametros del objeto.
        var mapa = new Dictionary<string, string>
        {
            ["nombre"]      = "nombre      = @Nombre",
            ["tipo"]        = "tipo        = @Tipo",
            ["nivel"]       = "nivel       = @Nivel",
            ["fechaInicio"] = "fecha_inicio = @FechaInicio",
            ["fechaCierre"] = "fecha_cierre = @FechaCierre",
            ["cohortes"]    = "cohortes    = @Cohortes",
            ["graduados"]   = "graduados   = @Graduados",
            ["ciudad"]      = "ciudad      = @Ciudad",
            ["facultad"]    = "facultad    = @Facultad"
        };

        // Se traduce cada campo enviado a su cláusula del mapa.
        // Un campo desconocido simplemente no entra (defensa en profundidad).
        List<string> asignaciones = campos
            .Where(mapa.ContainsKey)               // solo columnas del mapa cerrado
            .Select(c => mapa[c])                  // → "fecha_inicio = @FechaInicio"
            .ToList();

        // Se arma el UPDATE con esas cláusulas fijas:
        // los nombres de columna salen del mapa y los valores de @parametros.
        string sql = $@"
            UPDATE programa
            SET    {string.Join(",\n                   ", asignaciones)}
            WHERE  id = @Id
              AND  activo = 1;";

        return await EjecutarUpdateAsync(sql, programa);
    }

    // ------------------------------------------------------------------
    // DELETE — borrado LÓGICO: activo = 0, jamás un DELETE físico (Artículo 4)
    // ------------------------------------------------------------------
    public async Task<int> RetirarAsync(int id)
    {
        // Nada de "DELETE FROM programa": la fila se conserva para siempre,
        // solo deja de estar disponible desde la API.
        // La segunda vez no matchea (activo ya es 0) → 0 filas → 404.
        const string sql = @"
            UPDATE programa
            SET    activo = 0
            WHERE  id = @id
              AND  activo = 1;";

        return await EjecutarUpdateAsync(sql, new { id });
    }
}
