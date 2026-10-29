namespace GestionProfesoral.Api.Modelos;

// Mapea la tabla `apoyo_profesoral` (5_data_model.md).
// Relación uno a uno con `estudios_realizados`: la clave es `estudios`.
public class ApoyoProfesoral
{
    // estudios INT NOT NULL — PK/FK a estudios_realizados(id).
    public int Estudios { get; set; }

    // con_apoyo TINYINT NOT NULL — booleano (0/1) en la base; la API lo
    // expone como true/false.
    public bool ConApoyo { get; set; }

    // institucion VARCHAR(45) NOT NULL — obligatoria.
    public string Institucion { get; set; } = "";

    // tipo VARCHAR(45) NOT NULL — obligatorio.
    public string Tipo { get; set; } = "";

    // activo BIT NOT NULL DEFAULT 1 — borrado LÓGICO (Artículo 4).
    public bool Activo { get; set; }
}
