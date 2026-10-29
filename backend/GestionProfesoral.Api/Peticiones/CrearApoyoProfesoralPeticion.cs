namespace GestionProfesoral.Api.Peticiones;

// Body del POST /api/apoyos-profesorales.
// La clave `estudios` viaja aquí porque la fila todavía no existe.
public class CrearApoyoProfesoralPeticion
{
    public int? Estudios { get; set; }              // obligatorio
    public bool? ConApoyo { get; set; }             // obligatorio (false es válido)
    public string? Institucion { get; set; }        // obligatoria
    public string? Tipo { get; set; }               // obligatorio

    // De solo lectura: si aparece en el body → 422.
    public bool? Activo { get; set; }
}
