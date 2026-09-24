namespace GestionProfesoral.Api.Peticiones;

// Body del PATCH /api/programas/{id} — CORRECCIÓN PARCIAL (Historia 2).
//
// Regla de lectura de esta clase: `null` = "el cliente NO envió este campo",
// así que el servicio conserva el valor que ya estaba en la base. Un PATCH solo
// toca lo que llega; el resto de los campos queda intacto (contraste didáctico
// con el PUT, que DEBE declarar todo el estado).
//
// (Un `null` escrito a mano en el JSON es indistinguible de un campo ausente:
// para vaciar la fecha de cierre se usa el PUT, que sí tiene esa semántica.)
public class ActualizarProgramaParcialPeticion
{
    public string? Nombre { get; set; }        // si llega vacío → 422 "obligatorio"
    public string? Tipo { get; set; }          // si llega, debe estar en la lista de 4
    public string? Nivel { get; set; }
    public string? FechaInicio { get; set; }   // si llega, "YYYY-MM-DD" estricto
    public string? FechaCierre { get; set; }
    public int? Cohortes { get; set; }         // si llega negativo → 422
    public int? Graduados { get; set; }        // Historia 2: permite corregir hacia arriba o abajo
    public string? Ciudad { get; set; }
    public string? Facultad { get; set; }

    // Sin `activo` ni `id`, por las mismas razones que en los otros dos verbos.
}
