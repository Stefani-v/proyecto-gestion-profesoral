namespace GestionProfesoral.Api.Peticiones;

// Body del PATCH /api/apoyos-profesorales/{estudios}.
// `null` = campo no enviado; body vacío → 422.
public class ActualizarApoyoProfesoralParcialPeticion
{
    public int? Estudios { get; set; }              // si llega, debe coincidir con la URL
    public bool? ConApoyo { get; set; }
    public string? Institucion { get; set; }
    public string? Tipo { get; set; }

    public bool? Activo { get; set; }               // no editable → 422
}
