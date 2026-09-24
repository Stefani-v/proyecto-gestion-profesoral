namespace GestionProfesoral.Api.Peticiones;

// Body del PATCH /api/lineas-investigacion/{id} — CORRECCIÓN PARCIAL.
//
// Historia 7, criterio 3 (6_contracts.md §3): por PATCH solo se puede
// cambiar `descripcion`. Para `nombre` LA PROPIEDAD NI SIQUIERA EXISTE:
// si el cliente lo manda, System.Text.Json lo ignora y el campo sigue
// igual — la restricción vive en el modelo, no en una comprobación.
//
// Regla de lectura: `null` = "el cliente NO envió este campo", así que el
// servicio conserva el valor que ya estaba en la base.
public class ActualizarLineaParcialPeticion
{
    public string? Descripcion { get; set; }   // si llega, valida obligatorio

    // Sin `nombre` (solo el PUT lo cambia), `id` (vive en la URL) ni
    // `activo` (solo el DELETE).
}
