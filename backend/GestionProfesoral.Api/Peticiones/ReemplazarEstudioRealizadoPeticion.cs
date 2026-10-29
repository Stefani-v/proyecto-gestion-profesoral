namespace GestionProfesoral.Api.Peticiones;

// Body del PUT /api/estudios-realizados/{id} — REEMPLAZO COMPLETO.
// Mismo body que el POST (sin `id`, que va en la URL).
public class ReemplazarEstudioRealizadoPeticion : EstudioRealizadoCamposPeticion
{
    public int? Docente { get; set; }               // obligatorio

    // El id va en la URL; si aparece en el body → 422 (campo no editable).
    public int? Id { get; set; }
}
