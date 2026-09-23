using Dapper;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

// Persistencia de `area_conocimiento` con DAPPER y SQL ESCRITO A MANO (Artículo 2):
// no hay Entity Framework ni nada que genere las consultas por nosotros —
// si una consulta existe, está aquí, visible, y sus valores van con @parametro.
//
// D-v1-2 / D-v1-12: el patrón común ("abrir conexión + ejecutar Dapper +
// mapear el resultado") vive en los métodos PROTEGIDOS de abajo, igual que
// en ProgramaRepositorio. Cada operación pública solo escribe SU SQL; el
// abrir la conexión no se repite método a método, así que hay un solo lugar
// que conoce la fábrica. (Este repositorio NACE con el molde aprobado en la
// compuerta — 4_research.md D-v1-12.)
public class AreaRepositorio : IRepositorioArea
{
    // La fábrica de conexiones llega por inyección de dependencias: la cadena
    // de conexión vive en la variable de entorno, jamás en este archivo (§5).
    private readonly SqlConnectionFactory _fabrica;

    public AreaRepositorio(SqlConnectionFactory fabrica)
    {
        _fabrica = fabrica;
    }

    // Las columnas snake_case (gran_area) se ALIASAN a PascalCase
    // (gran_area AS GranArea): Dapper empareja por nombre de propiedad,
    // y el alias es lo que hace que "GranArea" en C# encuentre su columna.
    // Los demás nombres (id, area, disciplina, activo) ya coinciden.
    private const string Columnas = @"
            id,
            gran_area  AS GranArea,
            area,
            disciplina,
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
    // Listado paginado — SOLO activas (Artículo 4: las inactivas no se listan)
    // ------------------------------------------------------------------
    public async Task<List<AreaConocimiento>> ObtenerTodosAsync(int limite)
    {
        // TOP (@limite) también se parametriza: el límite llega como @limite,
        // no se pega al texto. ORDER BY id hace estable la página.
        const string sql = $@"
            SELECT TOP (@limite)
            {Columnas}
            FROM   area_conocimiento
            WHERE  activo = 1
            ORDER  BY id;";

        return await EjecutarQueryAsync<AreaConocimiento>(sql, new { limite });
    }

    // ------------------------------------------------------------------
    // Total GLOBAL de activas — sin TOP, sin límite (C6)
    // ------------------------------------------------------------------
    public async Task<int> ContarActivasAsync()
    {
        // COUNT(*) sobre la tabla activa completa: el "total" del sobre.
        const string sql = @"
            SELECT COUNT(*)
            FROM   area_conocimiento
            WHERE  activo = 1;";

        return await EjecutarEscalarAsync<int>(sql);
    }

    // ------------------------------------------------------------------
    // Consulta por id — null si no existe o está retirada (→ 404 en el servicio)
    // ------------------------------------------------------------------
    public async Task<AreaConocimiento?> ObtenerPorIdAsync(string id)
    {
        // activo = 1 en el WHERE: una retirada responde "no encontrada" desde
        // afuera aunque la fila siga en la base (C1 / Artículo 4).
        const string sql = $@"
            SELECT {Columnas}
            FROM   area_conocimiento
            WHERE  id = @id
              AND  activo = 1;";

        return await EjecutarPrimeroAsync<AreaConocimiento>(sql, new { id });
    }

    // ------------------------------------------------------------------
    // Existe (sin filtrar activo) — el soporte del 409 del POST (C3)
    // ------------------------------------------------------------------
    public async Task<bool> ExisteAsync(string id)
    {
        // SIN "AND activo = 1" a propósito: un id retirado sigue ocupado y
        // crear uno nuevo con la misma clave debe responder 409 (C3 / D-v1-11).
        // SELECT 1 devuelve null si no hay fila → 0, o 1 si la hay.
        const string sql = @"
            SELECT 1
            FROM   area_conocimiento
            WHERE  id = @id;";

        return await EjecutarEscalarAsync<int>(sql, new { id }) == 1;
    }

    // ------------------------------------------------------------------
    // Crear — INSERT con la clave NATURAL que decidió quien registra (C2)
    // ------------------------------------------------------------------
    public async Task<int> CrearAsync(AreaConocimiento area)
    {
        // Sin SCOPE_IDENTITY(): el id no lo asigna el sistema, viene en el
        // objeto. activo = 1 se escribe fijo: el cliente no puede crear algo
        // inactivo. Si la PK ya existe, SQL Server rechaza → 0 filas → el
        // servicio ya lo detectó antes con ExisteAsync (409), esto es la red
        // de seguridad ante una carrera.
        const string sql = @"
            INSERT INTO area_conocimiento
                (id, gran_area, area, disciplina, activo)
            VALUES
                (@Id, @GranArea, @Area, @Disciplina, 1);";

        return await EjecutarUpdateAsync(sql, area);
    }

    // ------------------------------------------------------------------
    // PUT — reemplazo COMPLETO: todas las columnas de negocio
    // ------------------------------------------------------------------
    public async Task<int> ReemplazarAsync(AreaConocimiento area)
    {
        // Escribe TODOS los campos (eso es lo que hace "completo" un PUT).
        // activo NO se toca aquí: el estado lógico solo lo mueve RetirarAsync.
        // Devuelve las filas afectadas: 0 → no existía/retirada → 404.
        const string sql = @"
            UPDATE area_conocimiento
            SET    gran_area   = @GranArea,
                   area        = @Area,
                   disciplina  = @Disciplina
            WHERE  id = @Id
              AND  activo = 1;";

        return await EjecutarUpdateAsync(sql, area);
    }

    // ------------------------------------------------------------------
    // PATCH — solo las columnas que el servicio pidió tocar
    // ------------------------------------------------------------------
    public async Task<int> ActualizarParcialAsync(AreaConocimiento area, IReadOnlyCollection<string> campos)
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
            ["granArea"]   = "gran_area   = @GranArea",
            ["area"]       = "area        = @Area",
            ["disciplina"] = "disciplina  = @Disciplina"
        };

        // Se traduce cada campo enviado a su cláusula del mapa.
        // Un campo desconocido simplemente no entra (defensa en profundidad).
        List<string> asignaciones = campos
            .Where(mapa.ContainsKey)               // solo columnas del mapa cerrado
            .Select(c => mapa[c])                  // → "gran_area = @GranArea"
            .ToList();

        // Se arma el UPDATE con esas cláusulas fijas:
        // los nombres de columna salen del mapa y los valores de @parametros.
        string sql = $@"
            UPDATE area_conocimiento
            SET    {string.Join(",\n                   ", asignaciones)}
            WHERE  id = @Id
              AND  activo = 1;";

        return await EjecutarUpdateAsync(sql, area);
    }

    // ------------------------------------------------------------------
    // DELETE — borrado LÓGICO: activo = 0, jamás un DELETE físico (Artículo 4)
    // ------------------------------------------------------------------
    public async Task<int> RetirarAsync(string id)
    {
        // Nada de "DELETE FROM area_conocimiento": la fila se conserva, solo
        // deja de estar disponible desde la API. La segunda vez no matchea
        // (activo ya es 0) → 0 filas → 404.
        const string sql = @"
            UPDATE area_conocimiento
            SET    activo = 0
            WHERE  id = @id
              AND  activo = 1;";

        return await EjecutarUpdateAsync(sql, new { id });
    }
}