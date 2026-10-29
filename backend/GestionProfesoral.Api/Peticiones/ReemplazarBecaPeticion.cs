namespace GestionProfesoral.Api.Peticiones;

// Body del PUT /api/becas/{estudios} — REEMPLAZO COMPLETO.
// La clave va en la URL; `fechaFin` puede quedar vacía (null = sin fecha de fin).
public class ReemplazarBecaPeticion
{
    public int? Estudios { get; set; }              // opcional; se comprueba contra la URL
    public string? Tipo { get; set; }               // obligatorio
    public string? Institucion { get; set; }        // obligatoria
    public string? FechaInicio { get; set; }        // obligatoria
    public string? FechaFin { get; set; }           // opcional

    public bool? Activo { get; set; }               // no editable → 422
}
