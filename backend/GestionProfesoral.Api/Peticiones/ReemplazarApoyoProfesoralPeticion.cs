namespace GestionProfesoral.Api.Peticiones;

// Body del PUT /api/apoyos-profesorales/{estudios} — REEMPLAZO COMPLETO.
// La clave va en la URL y no cambia; si se repite en el body, debe coincidir.
public class ReemplazarApoyoProfesoralPeticion
{
    public int? Estudios { get; set; }              // opcional; se comprueba contra la URL
    public bool? ConApoyo { get; set; }             // obligatorio
    public string? Institucion { get; set; }        // obligatoria
    public string? Tipo { get; set; }               // obligatorio

    public bool? Activo { get; set; }               // no editable → 422
}
