namespace GestionProfesoral.Api.Peticiones;

// Body del PUT /api/redes/{idr} — REEMPLAZO COMPLETO (Artículo 8).
//
// nombre y pais llegan completos (obligatorios): un PUT que olvidara
// `pais` lo "borraría en silencio", justo lo que el Artículo 8 prohíbe.
//
// `url` SIGUE siendo opcional aquí — mismo tratamiento que fechaCierre en
// el PUT de programa: enviar null (u omitirla) no es "olvidarla", es
// DECLARARLA vacía. Vaciar la url es semántica del PUT (la del PATCH es
// corregir, ver ActualizarRedParcialPeticion).
//
// Tampoco hay `idr` ni `activo`: el idr vive en la URL (lo asigna la base,
// C2) y `activo` no lo decide el cliente (Artículo 4).
public class ReemplazarRedPeticion
{
    public string? Nombre { get; set; }        // obligatorio

    public string? Url { get; set; }           // opcional (null = sin url)

    public string? Pais { get; set; }          // obligatorio
}
