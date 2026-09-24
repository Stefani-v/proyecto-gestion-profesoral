namespace GestionProfesoral.Api.Peticiones;

// Body del PUT /api/terminos-clave/{termino} — REEMPLAZO COMPLETO (Artículo 8).
//
// El `termino` se exige de nuevo en el cuerpo y debe COINCIDIR con el de la
// URL — si difiere → 422. Se declara la clave completa, pero en la práctica
// solo terminoIngles cambia: la clave no se renombra porque ES la identidad
// (para eso se retira y se crea otro término — 6_contracts.md §2).
//
// Los campos van anulables para que el servicio distinga "no lo envió"
// (→ 422 con mensaje propio) de un valor válido (→ 200).
public class ReemplazarTerminoPeticion
{
    // OBLIGATORIO y, en el PUT, debe coincidir con la URL.
    public string? Termino { get; set; }

    public string? TerminoIngles { get; set; }   // obligatorio (único editable)

    // Sin `activo`: no lo decide el cliente (Artículo 4).
}
