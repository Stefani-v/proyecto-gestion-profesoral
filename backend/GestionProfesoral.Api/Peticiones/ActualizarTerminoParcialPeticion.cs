namespace GestionProfesoral.Api.Peticiones;

// Body del PATCH /api/terminos-clave/{termino} — CORRECCIÓN PARCIAL.
//
// Regla de lectura de esta clase: `null` = "el cliente NO envió este campo",
// así que el servicio conserva el valor que ya estaba en la base.
//
// Solo aparece terminoIngles: el contrato dice que el PATCH "corrige
// terminoIngles" (6_contracts.md §2), y el término (la clave) no es
// editable por ningún verbo que no sea crear/retirar.
public class ActualizarTerminoParcialPeticion
{
    public string? TerminoIngles { get; set; }   // si llega, valida obligatorio

    // Sin `termino` (la identidad no se toca) ni `activo` (solo el DELETE).
}
