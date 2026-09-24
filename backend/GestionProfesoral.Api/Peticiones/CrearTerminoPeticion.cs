namespace GestionProfesoral.Api.Peticiones;

// Body del POST /api/terminos-clave (Historia 6).
// UNA CLASE POR VERBO (3_plan.md), igual que en los recursos anteriores.
//
// Todos los campos son ANULABLES a propósito:
//   · si el cliente no envía uno, aquí llega `null`
//   · y el SERVICIO lo convierte en el 422 con el mensaje exacto del contrato
// Si en cambio los marcáramos [Required], el framework respondería 400 con un
// ProblemDetails que NO es el sobre {error, detalles} que exige 6_contracts.md.
public class CrearTerminoPeticion
{
    // termino NVARCHAR(150) — la clave natural la asigna quien registra:
    // texto libre (con espacios), obligatorio (422 si falta).
    public string? Termino { get; set; }

    // termino_ingles NVARCHAR(150) — obligatorio (422 si falta).
    public string? TerminoIngles { get; set; }

    // No existe la propiedad `activo`: el contrato prohíbe que el cliente
    // edite el estado lógico; solo lo mueve el endpoint de retirar.
}
