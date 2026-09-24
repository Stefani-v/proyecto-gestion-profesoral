namespace GestionProfesoral.Api.Peticiones;

// Body del PUT /api/areas-conocimiento/{id} — REEMPLAZO COMPLETO (Artículo 8).
//
// Igual forma que el POST (6_contracts.md §1): el `id` se exige de nuevo en
// el cuerpo y debe COINCIDIR con el de la URL — si difiere → 422 (el PUT
// declara el identificador natural completo, como un reemplazo que se
// "re-nombra" no se permite).
//
// Los campos siguen siendo anulables para poder distinguir "no lo envió"
// (→ 422 con mensaje propio) de un valor válido (→ 200).
public class ReemplazarAreaPeticion
{
    // id VARCHAR(6) — OBLIGATORIO y, en el PUT, debe coincidir con la URL.
    public string? Id { get; set; }

    public string? GranArea { get; set; }      // obligatorio
    public string? Area { get; set; }          // obligatorio
    public string? Disciplina { get; set; }    // obligatorio

    // Sin `activo`: no lo decide el cliente (Artículo 4).
}