namespace GestionProfesoral.Api.Peticiones;

// Body del POST /api/becas.
public class CrearBecaPeticion
{
    public int? Estudios { get; set; }              // obligatorio
    public string? Tipo { get; set; }               // obligatorio
    public string? Institucion { get; set; }        // obligatoria
    public string? FechaInicio { get; set; }        // obligatoria, "YYYY-MM-DD"
    public string? FechaFin { get; set; }           // opcional; si existe, >= fechaInicio

    // De solo lectura: si aparece en el body → 422.
    public bool? Activo { get; set; }
}
