namespace GestionProfesoral.Api.Peticiones;

// Body del PATCH /api/becas/{estudios}.
// `null` = campo no enviado; body vacío → 422.
public class ActualizarBecaParcialPeticion
{
    public int? Estudios { get; set; }              // si llega, debe coincidir con la URL
    public string? Tipo { get; set; }
    public string? Institucion { get; set; }
    public string? FechaInicio { get; set; }
    public string? FechaFin { get; set; }

    public bool? Activo { get; set; }               // no editable → 422
}
