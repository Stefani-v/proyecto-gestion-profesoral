namespace GestionProfesoral.Api.Modelos;

// Mapea la tabla `beca` (5_data_model.md).
// Relación uno a uno con `estudios_realizados`: la clave es `estudios`.
public class Beca
{
    // estudios INT NOT NULL — PK/FK a estudios_realizados(id).
    public int Estudios { get; set; }

    // tipo VARCHAR(45) NOT NULL — obligatorio.
    public string Tipo { get; set; } = "";

    // institucion VARCHAR(80) NOT NULL — obligatoria.
    public string Institucion { get; set; } = "";

    // fecha_inicio DATE NOT NULL — obligatoria, YYYY-MM-DD.
    public DateOnly FechaInicio { get; set; }

    // fecha_fin DATE NULL — opcional; si existe, no anterior a fecha_inicio.
    public DateOnly? FechaFin { get; set; }

    // activo BIT NOT NULL DEFAULT 1 — borrado LÓGICO (Artículo 4).
    public bool Activo { get; set; }
}
