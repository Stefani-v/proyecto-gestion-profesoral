using Dapper;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

// Persistencia de `termino_clave` con DAPPER y SQL ESCRITO A MANO (Artículo 2):
// no hay Entity Framework ni nada que genere las consultas por nosotros —
// si una consulta existe, está aquí, visible, y sus valores van con @parametro.
//
// D-v1-2 / D-v1-12: el patrón común ("abrir conexión + ejecutar Dapper +
// mapear el resultado") vive en los métodos PROTEGIDOS de abajo, igual que
// en ProgramaRepositorio y AreaRepositorio. Cada operación pública solo
// escribe SU SQL. (Este repositorio NACE con el molde aprobado en la
// compuerta — 4_research.md D-v1-12.)
public class TerminoRepositorio : IRepositorioTermino
{
    // La fábrica de conexiones llega por inyección de dependencias: la cadena
    // de conexión vive en la variable de entorno, jamás en este archivo (§5).
    private readonly SqlConnectionFactory _fabrica;

    public TerminoRepositorio(SqlConnectionFactory fabrica)
    {
        _fabrica = fabrica;
    }

    // termino_ingles (snake_case) se ALIASA a TerminoIngles: Dapper empareja
    // por nombre de propiedad. termino y activo ya coinciden con los de C#.
    private const string Columnas = @"
            termino,
            termino_ingles AS TerminoIngles,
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

    // Un valor único: COUNT(*), o un 1/0 detectado por SELECT 1.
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
    public async Task<List<TerminoClave>> ObtenerTodosAsync(int limite)
    {
        // TOP (@limite) también se parametriza: el límite llega como @limite,
        // no se pega al texto. ORDER BY termino hace estable la página.
        const string sql = $@"
            SELECT TOP (@limite)
            {Columnas}
            FROM   termino_clave
            WHERE  activo = 1
            ORDER  BY termino;";

        return await EjecutarQueryAsync<TerminoClave>(sql, new { limite });
    }

    // ------------------------------------------------------------------
    // Total GLOBAL de activos — sin TOP, sin límite (C6)
    // ------------------------------------------------------------------
    public async Task<int> ContarActivasAsync()
    {
        // COUNT(*) sobre la tabla activa completa: el "total" del sobre.
        // Aquí puede devolver 0 de verdad: esta tabla no lleva siembra.
        const string sql = @"
            SELECT COUNT(*)
            FROM   termino_clave
            WHERE  activo = 1;";

        return await EjecutarEscalarAsync<int>(sql);
    }

    // ------------------------------------------------------------------
    // Consulta por la clave — null si no existe o está retirada (→ 404)
    // ------------------------------------------------------------------
    public async Task<TerminoClave?> ObtenerPorTerminoAsync(string termino)
    {
        // activo = 1 en el WHERE: un retirado responde "no encontrado" desde
        // afuera aunque la fila siga en la base (C1 / Artículo 4).
        const string sql = $@"
            SELECT {Columnas}
            FROM   termino_clave
            WHERE  termino = @termino
              AND  activo = 1;";

        return await EjecutarPrimeroAsync<TerminoClave>(sql, new { termino });
    }

    // ------------------------------------------------------------------
    // Existe (sin filtrar activo) — el soporte del 409 del POST (C3)
    // ------------------------------------------------------------------
    public async Task<bool> ExisteAsync(string termino)
    {
        // SIN "AND activo = 1" a propósito: un término retirado sigue
        // ocupando su clave y re-crearlo debe responder 409 (C3 / D-v1-11).
        // SELECT 1 devuelve null si no hay fila → 0, o 1 si la hay.
        const string sql = @"
            SELECT 1
            FROM   termino_clave
            WHERE  termino = @termino;";

        return await EjecutarEscalarAsync<int>(sql, new { termino }) == 1;
    }

    // ------------------------------------------------------------------
    // Crear — INSERT con la clave NATURAL que decidió quien registra
    // ------------------------------------------------------------------
    public async Task<int> CrearAsync(TerminoClave termino)
    {
        // Sin SCOPE_IDENTITY(): la clave no la asigna el sistema, viene en el
        // objeto. activo = 1 se escribe fijo: el cliente no puede crear algo
        // inactivo. El duplicado normal lo detecta el servicio con
        // ExisteAsync (409); si DOS peticiones pasan ese filtro a la vez,
        // SQL Server rechaza la segunda con violación de PRIMARY KEY — eso
        // es una EXCEPCIÓN, no "0 filas" — y el middleware la traduce al
        // 500 genérico del Artículo 9. La carrera es de milisegundos y el
        // contrato no define ese caso (la ventana no justifica más andamioje).
        const string sql = @"
            INSERT INTO termino_clave
                (termino, termino_ingles, activo)
            VALUES
                (@Termino, @TerminoIngles, 1);";

        return await EjecutarUpdateAsync(sql, termino);
    }

    // ------------------------------------------------------------------
    // PUT — reemplazo COMPLETO: la clave (igual que la URL) + su traducción
    // ------------------------------------------------------------------
    public async Task<int> ReemplazarAsync(TerminoClave termino)
    {
        // Solo termino_ingles se ESCRIBE: la columna termino es la PK y §2
        // prohíbe renombrarla por PUT (el servicio ya exigió que el body
        // traiga exactamente la misma clave que la URL). "Completo" aquí
        // significa todos los campos EDITABLES — que en este recurso es uno.
        // activo NO se toca: el estado lógico solo lo mueve RetirarAsync.
        // Devuelve las filas afectadas: 0 → no existía/retirada → 404.
        const string sql = @"
            UPDATE termino_clave
            SET    termino_ingles = @TerminoIngles
            WHERE  termino = @Termino
              AND  activo = 1;";

        return await EjecutarUpdateAsync(sql, termino);
    }

    // ------------------------------------------------------------------
    // PATCH — solo las columnas que el servicio pidió tocar
    // ------------------------------------------------------------------
    public async Task<int> ActualizarParcialAsync(TerminoClave termino, IReadOnlyCollection<string> campos)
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
            ["terminoIngles"] = "termino_ingles = @TerminoIngles"
        };

        // Se traduce cada campo enviado a su cláusula del mapa.
        // Un campo desconocido simplemente no entra (defensa en profundidad).
        List<string> asignaciones = campos
            .Where(mapa.ContainsKey)               // solo columnas del mapa cerrado
            .Select(c => mapa[c])                  // → "termino_ingles = @TerminoIngles"
            .ToList();

        // Se arma el UPDATE con esas cláusulas fijas:
        // los nombres de columna salen del mapa y los valores de @parametros.
        string sql = $@"
            UPDATE termino_clave
            SET    {string.Join(",\n                   ", asignaciones)}
            WHERE  termino = @Termino
              AND  activo = 1;";

        return await EjecutarUpdateAsync(sql, termino);
    }

    // ------------------------------------------------------------------
    // DELETE — borrado LÓGICO: activo = 0, jamás un DELETE físico (Artículo 4)
    // ------------------------------------------------------------------
    public async Task<int> RetirarAsync(string termino)
    {
        // Nada de "DELETE FROM termino_clave": la fila se conserva, solo
        // deja de estar disponible desde la API — y su clave sigue ocupada.
        // La segunda vez no matchea (activo ya es 0) → 0 filas → 404.
        const string sql = @"
            UPDATE termino_clave
            SET    activo = 0
            WHERE  termino = @termino
              AND  activo = 1;";

        return await EjecutarUpdateAsync(sql, new { termino });
    }
}
