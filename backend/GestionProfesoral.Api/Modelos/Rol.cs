namespace GestionProfesoral.Api.Modelos;

public class Rol
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public bool Activo { get; set; }
    public DateTime FechaCreacion { get; set; }
}

public class Ruta
{
    public int Id { get; set; }
    public string Clave { get; set; } = "";
    public string? Descripcion { get; set; }
    public bool Activo { get; set; }
}

// Proyecciones para los listados y detalles.
public class RolBasico
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
}

public class UsuarioListItem
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string? NombreCompleto { get; set; }
    public DateTime FechaCreacion { get; set; }
    public List<string> Roles { get; set; } = new();
}

public class UsuarioDetalle
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string? NombreCompleto { get; set; }
    public DateTime FechaCreacion { get; set; }
    public List<RolBasico> Roles { get; set; } = new();
}

public class RolListItem
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public DateTime FechaCreacion { get; set; }
    public int UsuariosActivos { get; set; }
}

public class RolDetalle
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public DateTime FechaCreacion { get; set; }
    public int UsuariosActivos { get; set; }
    public List<Ruta> Permisos { get; set; } = new();
}
