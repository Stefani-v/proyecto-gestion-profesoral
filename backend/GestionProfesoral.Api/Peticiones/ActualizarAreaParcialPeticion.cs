namespace GestionProfesoral.Api.Peticiones;

// Body del PATCH /api/areas-conocimiento/{id} — CORRECCIÓN PARCIAL (Historia 2).
//
// Regla de lectura de esta clase: `null` = "el cliente NO envió este campo",
// así que el servicio conserva el valor que ya estaba en la base.
//
// El `id` NO aparece aquí a propósito: es la clave natural del catálogo
// y no se puede cambiar por PATCH (6_contracts.md §1) — el identificador
// es la identidad, no un dato editable.
public class ActualizarAreaParcialPeticion
{
    public string? GranArea { get; set; }      // si llega, valida obligatorio
    public string? Area { get; set; }          // si llega, valida obligatorio
    public string? Disciplina { get; set; }    // si llega, valida obligatorio

    // Sin `activo` ni `id`, por las mismas razones que en los otros verbos.
}