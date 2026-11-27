namespace GestionProfesoral.Api.Peticiones;

public class CrearRolPeticion
{
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
}

public class ReemplazarRolPeticion
{
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
}

public class ActualizarRolParcialPeticion
{
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
}

public class ReemplazarPermisosPeticion
{
    public List<string>? Rutas { get; set; }
}
