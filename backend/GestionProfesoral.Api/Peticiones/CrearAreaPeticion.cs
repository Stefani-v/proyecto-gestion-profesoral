namespace GestionProfesoral.Api.Peticiones;

// Body del POST /api/areas-conocimiento (Historia 5).
// UNA CLASE POR VERBO (3_plan.md): el POST y el PUT difieren aquí en que
// en el POST el id ES el campo que se asigna, mientras el PUT lo recibe
// en la URL; el PATCH no toca ni la una ni el otro.
//
// Todos los campos son ANULABLES a propósito:
//   · si el cliente no envía uno, aquí llega `null`
//   · y el SERVICIO lo convierte en el 422 con el mensaje exacto del contrato
// Si en cambio los marcáramos [Required], el framework respondería 400 con un
// ProblemDetails que NO es el sobre {error, detalles} que exige 6_contracts.md.
public class CrearAreaPeticion
{
    // id VARCHAR(6) — el identificador natural lo asigna quien registra (C2):
    // son los códigos del catálogo institucional. Obligatorio y de EXACTAMENTE
    // 6 caracteres (422 si no).
    public string? Id { get; set; }

    // gran_area NVARCHAR(150) — obligatorio.
    public string? GranArea { get; set; }

    // area NVARCHAR(150) — obligatorio.
    public string? Area { get; set; }

    // disciplina NVARCHAR(150) — obligatorio.
    public string? Disciplina { get; set; }

    // OJO: no existe la propiedad `activo`. El contrato prohíbe que el cliente
    // edite ese campo: solo lo mueve el endpoint de retirar (borrado lógico).
}