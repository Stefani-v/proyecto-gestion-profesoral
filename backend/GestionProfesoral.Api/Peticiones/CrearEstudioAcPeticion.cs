namespace GestionProfesoral.Api.Peticiones;

// Body del POST /api/estudios-area.
// Tabla puente sin atributos: solo la pareja de claves.
public class CrearEstudioAcPeticion
{
    public int? Estudio { get; set; }                       // obligatorio
    public string? AreaConocimiento { get; set; }           // obligatoria

    // De solo lectura: si aparece en el body → 422.
    public bool? Activo { get; set; }
}
