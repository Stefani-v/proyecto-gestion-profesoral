namespace GestionProfesoral.Api.Peticiones;

// Body del POST /api/lineas-investigacion (6_contracts.md §3).
// UNA CLASE POR VERBO (3_plan.md), igual que en los recursos anteriores.
//
// Todos los campos son ANULABLES a propósito:
//   · si el cliente no envía uno, aquí llega `null`
//   · y el SERVICIO lo convierte en el 422 con el mensaje exacto del contrato
// Si en cambio los marcáramos [Required], el framework respondería 400 con un
// ProblemDetails que NO es el sobre {error, detalles} que exige 6_contracts.md.
public class CrearLineaPeticion
{
    // nombre NVARCHAR(200) — obligatorio (422 si falta). Aquí NO hay 409:
    // a diferencia de áreas/términos, el nombre NO es la clave (la clave es
    // el id que asigna la base), así que dos líneas pueden llamarse igual.
    public string? Nombre { get; set; }

    // descripcion NVARCHAR(MAX) — obligatoria (422 si falta).
    public string? Descripcion { get; set; }

    // No existe `id` (lo autogenera el IDENTITY, C2) ni `activo` (no lo
    // decide el cliente: solo lo mueve el endpoint de retirar).
}
