namespace GestionProfesoral.Api.Peticiones;

// Body del POST /api/redes (6_contracts.md §5).
// UNA CLASE POR VERBO (3_plan.md), igual que en los recursos anteriores.
//
// Todos los campos son ANULABLES a propósito:
//   · si el cliente no envía uno, aquí llega `null`
//   · y el SERVICIO lo convierte en el 422 con el mensaje exacto del contrato
// Si en cambio los marcáramos [Required], el framework respondería 400 con un
// ProblemDetails que NO es el sobre {error, detalles} que exige 6_contracts.md.
public class CrearRedPeticion
{
    // nombre NVARCHAR(200) — obligatorio (422 si falta). No es la clave (la
    // clave es el idr que asigna la base): dos redes pueden llamarse igual.
    public string? Nombre { get; set; }

    // url NVARCHAR(300) — OPCIONAL (Historia 4 / §5): omitirla da 201 con
    // "url": null, jamás 422. Un "" se normaliza a null en el servicio (la
    // representación de "sin url" es null, no cadena vacía).
    public string? Url { get; set; }

    // pais NVARCHAR(100) — obligatorio (422 si falta).
    public string? Pais { get; set; }

    // No existe `idr` (lo autogenera el IDENTITY, C2) ni `activo` (no lo
    // decide el cliente: solo lo mueve el endpoint de retirar).
}
