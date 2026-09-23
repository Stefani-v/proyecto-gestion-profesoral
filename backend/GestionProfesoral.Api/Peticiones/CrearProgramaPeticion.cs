namespace GestionProfesoral.Api.Peticiones;

// Body del POST /api/programas.
// el POST y el PUT no exigen lo mismo,
// y mezclarlos en una sola clase es como perder el contraste didáctico.
//
// Todos los campos son anulables a propósito:
//   · si el cliente no envía uno, aquí llega 'null'
//   · y el SERVICIO lo convierte en el 422 con el mensaje exacto del contrato
// Si en cambio los marcáramos [Required], el framework respondería 400 con un
// ProblemDetails que NO es el sobre {error, detalles} que exige el spec kit
public class CrearProgramaPeticion
{
    public string? Nombre { get; set; }

    public string? Tipo { get; set; }

    public string? Nivel { get; set; }

    // fechaInicio — obligatoria, estrictamente "YYYY-MM-DD".
    // Se recibe como TEXTO y no como DateOnly: así el servicio puede rechazar
    // "15/01/1998" o "2020-13-99" con el 422 y el mensaje exactos del contrato
    public string? FechaInicio { get; set; }

    public string? FechaCierre { get; set; }

    public int? Cohortes { get; set; }

    public int? Graduados { get; set; }

    public string? Ciudad { get; set; }

    public string? Facultad { get; set; }

    // OJO: no existe la propiedad 'activo'. El contrato prohíbe que el cliente
    // edite ese campo: solo lo mueve el endpoint de retirar (borrado lógico).
}