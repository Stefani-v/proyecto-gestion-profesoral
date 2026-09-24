using Dapper;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

// Persistencia de `linea_investigacion` con DAPPER y SQL ESCRITO A MANO
// (Artículo 2): no hay Entity Framework ni nada que genere las consultas.
// Si una consulta existe, está aquí, visible, y sus valores van con @parametro.
//
// D-v1-2 / D-v1-12: el patrón común ("abrir conexión + ejecutar Dapper +
// mapear el resultado") vive en los métodos PROTEGIDOS de abajo, igual que
// en ProgramaRepositorio y TerminoRepositorio. Cada operación pública solo
// escribe SU SQL. (Nace con el molde aprobado en la compuerta.)
public class LineaRepositorio : IRepositorioLinea
{
    // La fábrica de conexiones llega por inyección de dependencias: la cadena
    // de conexión vive en la variable de entorno, jamás en este archivo (§5).
    private readonly SqlConnectionFactory _fabrica;

    public LineaRepositorio(SqlConnectionFactory fabrica)
    {
        _fabrica = fabrica;
    }

    // Columnas en minúsculas que COINCIDEN con las propiedades en PascalCase:
    // Dapper empareja sin alias, como en Programa (id→Id, nombre→Nombre,
    // descripcion→Descripcion, activo→Activo).
    private const string Columnas = @"
            id,
            nombre,
            descripcion,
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
    public async Task<List<LineaInvestigacion>> ObtenerTodosAsync(int limite)
    {
        // TOP (@limite) también se parametriza: el límite llega como @limite,
        // no se pega al texto. ORDER BY id hace estable la página.
        const string sql = $@"
            SELECT TOP (@limite)
            {Columnas}
            FROM   linea_investigacion
            WHERE  activo = 1
            ORDER  BY id;";

        return await EjecutarQueryAsync<LineaInvestigacion>(sql, new { limite });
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
            FROM   linea_investigacion
            WHERE  activo = 1;";

        return await EjecutarEscalarAsync<int>(sql);
    }

    // ------------------------------------------------------------------
    // Consulta por id — null si no existe o está retirada (→ 404 en el servicio)
    // ------------------------------------------------------------------
    public async Task<LineaInvestigacion?> ObtenerPorIdAsync(int id)
    {
        // activo = 1 en el WHERE: una retirada responde "no encontrada" desde
        // afuera aunque la fila siga en la base (C1 / Artículo 4).
        const string sql = $@"
            SELECT {Columnas}
            FROM   linea_investigacion
            WHERE  id = @id
              AND  activo = 1;";

        return await EjecutarPrimeroAsync<LineaInvestigacion>(sql, new { id });
    }

    // ------------------------------------------------------------------
    // Crear — INSERT y el id que asignó el sistema (IDENTITY / C2)
    // ------------------------------------------------------------------
    public async Task<int> CrearAsync(LineaInvestigacion linea)
    {
        // Dos sentencias en el mismo lote: INSERT + SCOPE_IDENTITY() devuelve
        // el id recién creado de ESTA conexión (no el de otro hilo).
        // activo = 1 se escribe fijo: el cliente no puede crear algo inactivo.
        // No hace falta ningún chequeo de duplicado: la clave no la elige
        // nadie, la autogenera el IDENTITY.
        const string sql = @"
            INSERT INTO linea_investigacion
                (nombre, descripcion, activo)
            VALUES
                (@Nombre, @Descripcion, 1);

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        // Dapper toma cada propiedad del objeto como @parametro (Nombre → @Nombre).
        return await EjecutarEscalarAsync<int>(sql, linea);
    }

    // ------------------------------------------------------------------
    // PUT — reemplazo COMPLETO: todas las columnas de negocio
    // ------------------------------------------------------------------
    public async Task<int> ReemplazarAsync(LineaInvestigacion linea)
    {
        // Escribe TODOS los campos (eso es lo que hace "completo" un PUT).
        // activo NO se toca aquí: el estado lógico solo lo mueve RetirarAsync.
        // Devuelve las filas afectadas: 0 → no existía/retirada → 404.
        const string sql = @"
            UPDATE linea_investigacion
            SET    nombre       = @Nombre,
                   descripcion  = @Descripcion
            WHERE  id = @Id
              AND  activo = 1;";

        return await EjecutarUpdateAsync(sql, linea);
    }

    // ------------------------------------------------------------------
    // PATCH — solo las columnas que el servicio pidió tocar
    // ------------------------------------------------------------------
    public async Task<int> ActualizarParcialAsync(LineaInvestigacion linea, IReadOnlyCollection<string> campos)
    {
        if (campos.Count == 0)
        {
            return 0;   // nada que actualizar (el servicio ya lo evita antes)
        }

        // Mapa cerrado: el nombre interno del campo → su cláusula SQL.
        // SOLO entra `descripcion` — el criterio 3 de la Historia 7 lo exige
        // así, y el hecho de que el mapa no tenga más entradas ES la garantía
        // (defensa en profundidad: ni una columna más puede entrar al SET).
        // Los VALORES van aparte, como @parametros del objeto.
        var mapa = new Dictionary<string, string>
        {
            ["descripcion"] = "descripcion = @Descripcion"
        };

        // Se traduce cada campo enviado a su cláusula del mapa.
        // Un campo desconocido simplemente no entra.
        List<string> asignaciones = campos
            .Where(mapa.ContainsKey)               // solo columnas del mapa cerrado
            .Select(c => mapa[c])                  // → "descripcion = @Descripcion"
            .ToList();

        // Se arma el UPDATE con esas cláusulas fijas:
        // los nombres de columna salen del mapa y los valores de @parametros.
        string sql = $@"
            UPDATE linea_investigacion
            SET    {string.Join(",\n                   ", asignaciones)}
            WHERE  id = @Id
              AND  activo = 1;";

        return await EjecutarUpdateAsync(sql, linea);
    }

    // ------------------------------------------------------------------
    // DELETE — borrado LÓGICO: activo = 0, jamás un DELETE físico (Artículo 4)
    // ------------------------------------------------------------------
    public async Task<int> RetirarAsync(int id)
    {
        // Nada de "DELETE FROM linea_investigacion": la fila se conserva, solo
        // deja de estar disponible desde la API. La segunda vez no matchea
        // (activo ya es 0) → 0 filas → 404.
        const string sql = @"
            UPDATE linea_investigacion
            SET    activo = 0
            WHERE  id = @id
              AND  activo = 1;";

        return await EjecutarUpdateAsync(sql, new { id });
    }
}
