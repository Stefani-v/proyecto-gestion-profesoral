namespace GestionProfesoral.Api.Peticiones;

// Body del PATCH /api/redes/{idr} — CORRECCIÓN PARCIAL (§5).
// El contrato no restringe campos: cualquier subconjunto de
// nombre/url/pais (como el PATCH de áreas), y el idr no se puede cambiar.
//
// Regla de lectura: `null` = "el cliente NO envió este campo", así que el
// servicio conserva el valor que ya estaba en la base.
public class ActualizarRedParcialPeticion
{
    // Si llega, valida obligatorio ("" → 422).
    public string? Nombre { get; set; }

    // OPCIONAL sin-validar (Historia 4): nunca produce 422. Y "" no vacía
    // nada — vaciar es semántica del PUT (mismo tratamiento que
    // fechaCierre en el PATCH de programa).
    public string? Url { get; set; }

    // Si llega, valida obligatorio ("" → 422).
    public string? Pais { get; set; }

    // Sin `idr` (vive en la URL) ni `activo` (solo el DELETE).
}
