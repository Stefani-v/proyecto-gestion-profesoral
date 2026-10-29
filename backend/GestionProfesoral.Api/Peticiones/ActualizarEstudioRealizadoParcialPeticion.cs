namespace GestionProfesoral.Api.Peticiones;

// Body del PATCH /api/estudios-realizados/{id} — CORRECCIÓN PARCIAL.
// `null` = "el cliente NO envió este campo": el servicio conserva el valor
// existente. Un body sin ningún campo → 422 (regla global de la v2).
public class ActualizarEstudioRealizadoParcialPeticion : EstudioRealizadoCamposPeticion
{
    public int? Docente { get; set; }               // si llega, se valida

    // El id va en la URL; si aparece en el body → 422 (campo no editable).
    public int? Id { get; set; }
}
