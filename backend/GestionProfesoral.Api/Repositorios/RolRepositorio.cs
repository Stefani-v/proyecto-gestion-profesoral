using System.Data;
using Dapper;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

public interface IRolRepositorio
{
    Task<(int total, List<RolListItem> datos)> ListarAsync(int limite);
    Task<RolDetalle?> ObtenerPorIdAsync(int id);
    Task<Rol?> ObtenerRolBasicoPorIdAsync(int id);
    Task<RolDetalle> CrearAsync(string nombre, string? descripcion);
    Task<RolDetalle?> ReemplazarAsync(int id, string nombre, string? descripcion);
    Task<int> RetirarAsync(int id);
    Task<List<Ruta>> ListarRutasAsync();
    Task<List<Ruta>> ReemplazarPermisosAsync(int rolId, List<string> claves);
}

public class RolRepositorio : IRolRepositorio
{
    private readonly SqlConnectionFactory _fabrica;
    public RolRepositorio(SqlConnectionFactory fabrica) => _fabrica = fabrica;

    private class RolFila
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string? Descripcion { get; set; }
        public string FechaCreacion { get; set; } = "";
        public int UsuariosActivos { get; set; }
    }

    private static DateTime ParseFecha(string s)
        => DateTime.TryParseExact(s, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var d)
            ? d : DateTime.Now;

    public async Task<(int total, List<RolListItem> datos)> ListarAsync(int limite)
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync("sp_listar_roles", new { limite }, commandType: CommandType.StoredProcedure);
        int total = await grid.ReadFirstOrDefaultAsync<int>();
        var filas = await grid.ReadAsync<RolFila>();

        var datos = filas.Select(f => new RolListItem
        {
            Id = f.Id,
            Nombre = f.Nombre,
            Descripcion = f.Descripcion,
            FechaCreacion = ParseFecha(f.FechaCreacion),
            UsuariosActivos = f.UsuariosActivos
        }).ToList();
        return (total, datos);
    }

    public async Task<RolDetalle?> ObtenerPorIdAsync(int id)
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync("sp_consultar_rol", new { id }, commandType: CommandType.StoredProcedure);
        var fila = await grid.ReadFirstOrDefaultAsync<RolFila>();
        if (fila is null) return null;

        var permisos = (await grid.ReadAsync<Ruta>()).ToList();
        return new RolDetalle
        {
            Id = fila.Id,
            Nombre = fila.Nombre,
            Descripcion = fila.Descripcion,
            FechaCreacion = ParseFecha(fila.FechaCreacion),
            UsuariosActivos = fila.UsuariosActivos,
            Permisos = permisos
        };
    }

    public async Task<Rol?> ObtenerRolBasicoPorIdAsync(int id)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.QueryFirstOrDefaultAsync<Rol>(
            "SELECT id, nombre, descripcion, activo, fecha_creacion AS FechaCreacion FROM rol WHERE id = @id",
            new { id },
            commandType: CommandType.Text);
    }

    public async Task<RolDetalle> CrearAsync(string nombre, string? descripcion)
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync("sp_crear_rol",
            new { nombre, descripcion },
            commandType: CommandType.StoredProcedure);
        var fila = await grid.ReadFirstOrDefaultAsync<RolFila>()
            ?? throw new InvalidOperationException("sp_crear_rol no devolvio la fila creada.");
        var permisos = (await grid.ReadAsync<Ruta>()).ToList();
        return new RolDetalle
        {
            Id = fila.Id,
            Nombre = fila.Nombre,
            Descripcion = fila.Descripcion,
            FechaCreacion = ParseFecha(fila.FechaCreacion),
            UsuariosActivos = fila.UsuariosActivos,
            Permisos = permisos
        };
    }

    public async Task<RolDetalle?> ReemplazarAsync(int id, string nombre, string? descripcion)
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync("sp_actualizar_rol",
            new { id, nombre, descripcion },
            commandType: CommandType.StoredProcedure);
        var fila = await grid.ReadFirstOrDefaultAsync<RolFila>();
        if (fila is null) return null;
        var permisos = (await grid.ReadAsync<Ruta>()).ToList();
        return new RolDetalle
        {
            Id = fila.Id,
            Nombre = fila.Nombre,
            Descripcion = fila.Descripcion,
            FechaCreacion = ParseFecha(fila.FechaCreacion),
            UsuariosActivos = fila.UsuariosActivos,
            Permisos = permisos
        };
    }

    public async Task<int> RetirarAsync(int id)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.ExecuteScalarAsync<int>("sp_eliminar_rol", new { id }, commandType: CommandType.StoredProcedure);
    }

    public async Task<List<Ruta>> ListarRutasAsync()
    {
        using var conexion = _fabrica.Crear();
        var filas = await conexion.QueryAsync<Ruta>("sp_listar_rutas", commandType: CommandType.StoredProcedure);
        return filas.ToList();
    }

    public async Task<List<Ruta>> ReemplazarPermisosAsync(int rolId, List<string> claves)
    {
        // sp_reemplazar_permisos_rol valida las claves y lanza 50000 si alguna
        // no existe o esta inactiva; el middleware lo traduce a 409. El servicio
        // valida antes para poder responder 422 con el detalle exacto del contrato.
        using var conexion = _fabrica.Crear();
        var clavesTexto = string.Join(",", claves);
        var filas = await conexion.QueryAsync<Ruta>("sp_reemplazar_permisos_rol",
            new { rol_id = rolId, claves = clavesTexto },
            commandType: CommandType.StoredProcedure);
        return filas.ToList();
    }
}
