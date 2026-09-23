namespace GestionProfesoral.Api.Peticiones;

// Body del POST /api/programas (Historia 1).
// UNA CLASE POR VERBO (3_plan.md): el POST y el PUT no exigen lo mismo,
// y mezclarlos en una sola clase es como perder el contraste didáctico.
//
// Todos los campos son anulables a propósito:
//   · si el cliente no envía uno, aquí llega `null`
//   · y el SERVICIO lo convierte en el 422 con el mensaje exacto del contrato
// Si en cambio los marcáramos [Required], el framework respondería 400 con un
// ProblemDetails que NO es el sobre {error, detalles} que exige 6_contracts.md.
public class CrearProgramaPeticion
{
    // nombre NVARCHAR(200) — obligatorio (Historia 1).
    public string? Nombre { get; set; }

    // tipo — obligatorio; solo pregrado | especializacion | maestria | doctorado.
    public string? Tipo { get; set; }

    // nivel NVARCHAR(100) — obligatorio.
    public string? Nivel { get; set; }

    // fechaInicio — obligatoria, estrictamente "YYYY-MM-DD".
    // Se recibe como TEXTO y no como DateOnly: así el servicio puede rechazar
    // "15/01/1998" o "2020-13-99" con el 422 y el mensaje exactos del contrato,
    // en lugar de dejar que el serializador se queje por su cuenta.
    public string? FechaInicio { get; set; }

    // fechaCierre — OPCIONAL: un programa activo todavía no tiene cierre (C5).
    public string? FechaCierre { get; set; }

    // cohortes — opcional en POST; si no llega, el servicio asume 0 (C5).
    public int? Cohortes { get; set; }

    // graduados — opcional en POST; si no llega, el servicio asume 0 (C5).
    public int? Graduados { get; set; }

    // ciudad NVARCHAR(100) — obligatoria.
    public string? Ciudad { get; set; }

    // facultad NVARCHAR(150) — obligatoria.
    public string? Facultad { get; set; }

    // OJO: no existe la propiedad `activo`. El contrato prohíbe que el cliente
    // edite ese campo: solo lo mueve el endpoint de retirar (borrado lógico).
}
