namespace GestionProfesoral.Api.Peticiones;

// Campos COMUNES de un estudio realizado. Todos son anulables a propósito:
//   · si el cliente no envía uno, aquí llega `null`
//   · y el SERVICIO lo convierte en el 422 con el mensaje del contrato
// Si los marcáramos [Required], el framework respondería 400 con ProblemDetails,
// que no es el sobre {error, detalles} de 6_contracts.md.
public abstract class EstudioRealizadoCamposPeticion
{
    public string? Titulo { get; set; }             // obligatorio
    public string? Universidad { get; set; }        // obligatoria
    public string? Fecha { get; set; }              // obligatoria, "YYYY-MM-DD"
    public string? Tipo { get; set; }               // pregrado | especializacion | maestria | doctorado
    public string? Ciudad { get; set; }             // obligatoria
    public bool? InsAcreditada { get; set; }        // obligatorio (false es un valor válido)
    public string? Metodologia { get; set; }        // obligatoria
    public string? PerfilEgresado { get; set; }     // obligatorio
    public string? Pais { get; set; }               // obligatorio

    // `activo` es de solo lectura: solo lo mueve DELETE. Si aparece en el
    // body, el servicio responde 422 (regla global de 6_contracts.md).
    public bool? Activo { get; set; }
}

// Body del POST /api/estudios-realizados.
// El docente SÍ viaja en el body en esta ruta; en la ruta anidada viene de la URL.
public class CrearEstudioRealizadoPeticion : EstudioRealizadoCamposPeticion
{
    public int? Docente { get; set; }               // obligatorio

    // Sin `id` ni `activo`: el id lo asigna la base y `activo` solo lo mueve DELETE.
}
