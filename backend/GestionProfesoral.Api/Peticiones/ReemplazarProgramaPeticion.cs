namespace GestionProfesoral.Api.Peticiones;

// Body del PUT /api/programas/{id} — REEMPLAZO COMPLETO (Artículo 8).
//
// Misma forma que el POST, con una diferencia de fondo que está en el SERVICIO:
// aquí cohortes y graduados TAMBIÉN son obligatorios (2_spec.md C5 / D-v1-9).
// El tipo sigue siendo anulable para poder distinguir "no lo envió" (→ 422 con
// mensaje propio) de "lo envió en 0" (→ 200).
//
// fechaCierre sigue siendo opcional: enviar `null` no es omitirlo, es DECLARARLO
// vacío — un reemplazo completo puede dejar el programa sin fecha de cierre.
public class ReemplazarProgramaPeticion
{
    public string? Nombre { get; set; }        // obligatorio
    public string? Tipo { get; set; }          // obligatorio + lista de 4 valores
    public string? Nivel { get; set; }         // obligatorio
    public string? FechaInicio { get; set; }   // obligatoria, "YYYY-MM-DD"
    public string? FechaCierre { get; set; }   // opcional (null = sin cierre)
    public int? Cohortes { get; set; }         // OBLIGATORIO en PUT (a diferencia del POST)
    public int? Graduados { get; set; }        // OBLIGATORIO en PUT (a diferencia del POST)
    public string? Ciudad { get; set; }        // obligatoria
    public string? Facultad { get; set; }      // obligatoria

    // Tampoco hay `activo` ni `id`: el id vive en la URL, y `activo` no lo
    // decide el cliente (Artículo 4).
}
