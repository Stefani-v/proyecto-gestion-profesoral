using System.Data;
using Dapper;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

public interface IUsuarioRepositorio
{
    Task<(int total, List<UsuarioListItem> datos)> ListarAsync(int limite);
    Task<UsuarioDetalle?> ObtenerPorIdAsync(int id);
    Task<UsuarioDetalle> CrearAsync(string username, string passwordHash, string email, string? nombreCompleto);
    Task<UsuarioDetalle?> ReemplazarAsync(int id, string username, string email, string? nombreCompleto);
    Task<int> RetirarAsync(int id);
    Task<int> CambiarPasswordAsync(int id, string passwordHash);
    Task<bool> AsignarRolAsync(int usuarioId, int rolId);
    Task<int> RetirarRolAsync(int usuarioId, int rolId);
    Task<bool> ExisteUsernameAsync(string username);
    Task<bool> ExisteEmailAsync(string email);
}

public class UsuarioRepositorio : IUsuarioRepositorio
{
    private readonly SqlConnectionFactory _fabrica;
    public UsuarioRepositorio(SqlConnectionFactory fabrica) => _fabrica = fabrica;

    // DTOs internos para leer las grillas (la fecha llega como texto YYYY-MM-DD).
    private class UsuarioFila
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string? NombreCompleto { get; set; }
        public string FechaCreacion { get; set; } = "";
    }

    private static DateTime ParseFecha(string s)
        => DateTime.TryParseExact(s, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var d)
            ? d : DateTime.Now;

    public async Task<(int total, List<UsuarioListItem> datos)> ListarAsync(int limite)
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync("sp_listar_usuarios", new { limite }, commandType: CommandType.StoredProcedure);
        int total = await grid.ReadFirstOrDefaultAsync<int>();
        var filas = await grid.ReadAsync<dynamic>();

        var datos = new List<UsuarioListItem>();
        foreach (var f in filas)
        {
            var item = new UsuarioListItem
            {
                Id = (int)f.id,
                Username = (string)f.username,
                Email = (string)f.email,
                NombreCompleto = (string?)f.nombreCompleto,
                FechaCreacion = ParseFecha((string)f.fechaCreacion),
            };
            string roles = (string?)f.roles ?? "";
            if (!string.IsNullOrWhiteSpace(roles))
            {
                item.Roles = roles.Split(',').Select(r => r.Trim()).Where(r => r.Length > 0).ToList();
            }
            datos.Add(item);
        }
        return (total, datos);
    }

    public async Task<UsuarioDetalle?> ObtenerPorIdAsync(int id)
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync("sp_consultar_usuario", new { id }, commandType: CommandType.StoredProcedure);
        var fila = await grid.ReadFirstOrDefaultAsync<UsuarioFila>();
        if (fila is null) return null;

        var roles = (await grid.ReadAsync<RolBasico>()).ToList();
        return new UsuarioDetalle
        {
            Id = fila.Id,
            Username = fila.Username,
            Email = fila.Email,
            NombreCompleto = fila.NombreCompleto,
            FechaCreacion = ParseFecha(fila.FechaCreacion),
            Roles = roles
        };
    }

    public async Task<UsuarioDetalle> CrearAsync(string username, string passwordHash, string email, string? nombreCompleto)
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync("sp_crear_usuario",
            new { username, password_hash = passwordHash, email, nombre_completo = nombreCompleto },
            commandType: CommandType.StoredProcedure);
        var fila = await grid.ReadFirstOrDefaultAsync<UsuarioFila>()
            ?? throw new InvalidOperationException("sp_crear_usuario no devolvio la fila creada.");
        var roles = (await grid.ReadAsync<RolBasico>()).ToList();
        return new UsuarioDetalle
        {
            Id = fila.Id,
            Username = fila.Username,
            Email = fila.Email,
            NombreCompleto = fila.NombreCompleto,
            FechaCreacion = ParseFecha(fila.FechaCreacion),
            Roles = roles
        };
    }

    public async Task<UsuarioDetalle?> ReemplazarAsync(int id, string username, string email, string? nombreCompleto)
    {
        using var conexion = _fabrica.Crear();
        var grid = await conexion.QueryMultipleAsync("sp_actualizar_usuario",
            new { id, username, email, nombre_completo = nombreCompleto },
            commandType: CommandType.StoredProcedure);
        var fila = await grid.ReadFirstOrDefaultAsync<UsuarioFila>();
        if (fila is null) return null;
        var roles = (await grid.ReadAsync<RolBasico>()).ToList();
        return new UsuarioDetalle
        {
            Id = fila.Id,
            Username = fila.Username,
            Email = fila.Email,
            NombreCompleto = fila.NombreCompleto,
            FechaCreacion = ParseFecha(fila.FechaCreacion),
            Roles = roles
        };
    }

    public async Task<int> RetirarAsync(int id)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.ExecuteScalarAsync<int>("sp_eliminar_usuario", new { id }, commandType: CommandType.StoredProcedure);
    }

    public async Task<int> CambiarPasswordAsync(int id, string passwordHash)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.ExecuteScalarAsync<int>("sp_cambiar_password_usuario", new { id, password_hash = passwordHash }, commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> AsignarRolAsync(int usuarioId, int rolId)
    {
        using var conexion = _fabrica.Crear();
        int creado = await conexion.ExecuteScalarAsync<int>("sp_asignar_rol_usuario", new { usuario_id = usuarioId, rol_id = rolId }, commandType: CommandType.StoredProcedure);
        return creado == 1;
    }

    public async Task<int> RetirarRolAsync(int usuarioId, int rolId)
    {
        using var conexion = _fabrica.Crear();
        return await conexion.ExecuteScalarAsync<int>("sp_retirar_rol_usuario", new { usuario_id = usuarioId, rol_id = rolId }, commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> ExisteUsernameAsync(string username)
    {
        using var conexion = _fabrica.Crear();
        var r = await conexion.QueryFirstOrDefaultAsync<int?>("SELECT 1 FROM usuario WHERE username = @username", new { username });
        return r.HasValue;
    }

    public async Task<bool> ExisteEmailAsync(string email)
    {
        using var conexion = _fabrica.Crear();
        var r = await conexion.QueryFirstOrDefaultAsync<int?>("SELECT 1 FROM usuario WHERE email = @email", new { email });
        return r.HasValue;
    }
}
