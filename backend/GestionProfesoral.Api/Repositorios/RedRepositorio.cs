using Dapper;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

// Persistencia de `red` con DAPPER y SQL ESCRITO A MANO (Artículo 2):
// no hay Entity Framework ni nada que genere las consultas.
// Si una consulta existe, está aquí, visible, y sus valores van con @parametro.
//
// D-v1-2 / D-v1-12: el patrón común ("abrir conexión + ejecutar Dapper +
// mapear el resultado") vive en los métodos PROTEGIDOS de abajo, igual que
// en LineaRepositorio y ProgramaRepositorio. Cada operación pública solo
// escribe SU SQL. (Nace con el molde aprobado en la compuerta.)
public class RedRepositorio : IRepositorioRed
{
    // La fábrica de conexiones llega por inyección de dependencias: la cadena
    // de conexión vive en la variable de entorno, jamás en este archivo (§5).
    private readonly SqlConnectionFactory _fabrica;

    public RedRepositorio(SqlConnectionFactory fabrica)
    {
        _fabrica = fabrica;
    }

    // Columnas en minúsculas que COINCIDEN con las propiedades en PascalCase:
    // Dapper empareja sin alias, como en Programa (idr→Idr, url→Url, etc.).
    private const string Columnas = @"
            idr,
            nombre,
            url,
            pais,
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
    // Listado paginado — SOLO activas (Artículo 4: las inactivas no se listan)
    // ------------------------------------------------------------------
    public async Task<List<Red>> ObtenerTodosAsync(int limite)
    {
        // TOP (@limite) también se parametriza: el límite llega como @limite,
        // no se pega al texto. ORDER BY idr hace estable la página.
        const string sql = $@"
            SELECT TOP (@limite)
            {Columnas}
            FROM   red
            WHERE  activo = 1
            ORDER  BY idr;";

        return await EjecutarQueryAsync<Red>(sql, new { limite });
    }

    // ------------------------------------------------------------------
    // Total GLOBAL de activas — sin TOP, sin límite (C6)
    // ------------------------------------------------------------------
    public async Task<int> ContarActivosAsync()
    {
        // COUNT(*) sobre la tabla activa completa: el "total" del sobre.
        // Aquí puede devolver 0 de verdad: esta tabla no lleva siembra.
        const string sql = @"
            SELECT COUNT(*)
            FROM   red
            WHERE  activo = 1;";

        return await EjecutarEscalarAsync<int>(sql);
    }

    // ------------------------------------------------------------------
    // Consulta por idr — null si no existe o está retirada (→ 404 en el servicio)
    // ------------------------------------------------------------------
    public async Task<Red?> ObtenerPorIdrAsync(int idr)
    {
        // activo = 1 en el WHERE: una retirada responde "no encontrada" desde
        // afuera aunque la fila siga en la base (C1 / Artículo 4).
        const string sql = $@"
            SELECT {Columnas}
            FROM   red
            WHERE  idr = @idr
              AND  activo = 1;";

        return await EjecutarPrimeroAsync<Red>(sql, new { idr });
    }

    // ------------------------------------------------------------------
    // Crear — INSERT y el idr que asignó el sistema (IDENTITY / C2)
    // ------------------------------------------------------------------
    public async Task<int> CrearAsync(Red red)
    {
        // Dos sentencias en el mismo lote: INSERT + SCOPE_IDENTITY() devuelve
        // el idr recién creado de ESTA conexión (no el de otro hilo).
        // activo = 1 se escribe fijo: el cliente no puede crear algo inactivo.
        // @Url llega como null cuando no hay url: se guarda NULL de verdad
        // (la columna es anulable — NVARCHAR(300) NULL).
        const string sql = @"
            INSERT INTO red
                (nombre, url, pais, activo)
            VALUES
                (@Nombre, @Url, @Pais, 1);

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        // Dapper toma cada propiedad del objeto como @parametro (Nombre → @Nombre).
        return await EjecutarEscalarAsync<int>(sql, red);
    }

    // ------------------------------------------------------------------
    // PUT — reemplazo COMPLETO: todas las columnas de negocio
    // ------------------------------------------------------------------
    public async Task<int> ReemplazarAsync(Red red)
    {
        // Escribe TODOS los campos (eso es lo que hace "completo" un PUT).
        // @Url null vacía la url (semántica del PUT): NULL de verdad, no "".
        // activo NO se toca aquí: el estado lógico solo lo mueve RetirarAsync.
        // Devuelve las filas afectadas: 0 → no existía/retirada → 404.
        const string sql = @"
            UPDATE red
            SET    nombre = @Nombre,
                   url    = @Url,
                   pais   = @Pais
            WHERE  idr = @idr
              AND  activo = 1;";

        return await EjecutarUpdateAsync(sql, red);
    }

    // ------------------------------------------------------------------
    // PATCH — solo las columnas que el servicio pidió tocar
    // ------------------------------------------------------------------
    public async Task<int> ActualizarParcialAsync(Red red, IReadOnlyCollection<string> campos)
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
            ["nombre"] = "nombre = @Nombre",
            ["url"]    = "url    = @Url",
            ["pais"]   = "pais   = @Pais"
        };

        // Se traduce cada campo enviado a su cláusula del mapa.
        // Un campo desconocido simplemente no entra (defensa en profundidad).
        List<string> asignaciones = campos
            .Where(mapa.ContainsKey)               // solo columnas del mapa cerrado
            .Select(c => mapa[c])                  // → "nombre = @Nombre", …
            .ToList();

        // Se arma el UPDATE con esas cláusulas fijas:
        // los nombres de columna salen del mapa y los valores de @parametros.
        string sql = $@"
            UPDATE red
            SET    {string.Join(",\n                   ", asignaciones)}
            WHERE  idr = @idr
              AND  activo = 1;";

        return await EjecutarUpdateAsync(sql, red);
    }

    // ------------------------------------------------------------------
    // DELETE — borrado LÓGICO: activo = 0, jamás un DELETE físico (Artículo 4)
    // ------------------------------------------------------------------
    public async Task<int> RetirarAsync(int idr)
    {
        // Nada de "DELETE FROM red": la fila se conserva, solo deja de estar
        // disponible desde la API. La segunda vez no matchea (activo ya es 0)
        // → 0 filas → 404.
        const string sql = @"
            UPDATE red
            SET    activo = 0
            WHERE  idr = @idr
              AND  activo = 1;";

        return await EjecutarUpdateAsync(sql, new { idr });
    }
}
