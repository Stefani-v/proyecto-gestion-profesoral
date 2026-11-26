namespace GestionProfesoral.Api.Modelos;

// Usuario del sistema de acceso (v3). Nunca incluye `password`: la base no
// la selecciona en listados ni detalles, y el repositorio no la mapea.
public class Usuario
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string? NombreCompleto { get; set; }
    public bool Activo { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaActualizacion { get; set; }
}

// DTO interno del repositorio de autenticación: SÍ lleva el hash, porque el
// servicio necesita verificarlo. No se serializa ni se devuelve.
public class UsuarioLogin
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public string Email { get; set; } = "";
    public string? NombreCompleto { get; set; }
    public bool Activo { get; set; }
}

// Proyección pública que devuelve /api/yo y /api/login.
public class YoUsuario
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string? NombreCompleto { get; set; }
}

public class YoRespuesta
{
    public YoUsuario Usuario { get; set; } = new();
    public List<string> Roles { get; set; } = new();
    public List<string> Permisos { get; set; } = new();
}

public class LoginRespuesta
{
    public string Token { get; set; } = "";
    public string ExpiraEn { get; set; } = "";
    public YoUsuario Usuario { get; set; } = new();
}
