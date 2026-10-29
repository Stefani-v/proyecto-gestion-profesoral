namespace GestionProfesoral.Api.Modelos;

// Mapea la tabla puente `estudio_ac` (5_data_model.md).
// Sin atributos editables: sus dos columnas forman la clave.
public class EstudioAc
{
    // estudio INT NOT NULL — PK/FK a estudios_realizados(id).
    public int Estudio { get; set; }

    // area_conocimiento VARCHAR(6) NOT NULL — PK/FK a area_conocimiento(id).
    public string AreaConocimiento { get; set; } = "";

    // activo BIT NOT NULL DEFAULT 1 — borrado LÓGICO (Artículo 4).
    public bool Activo { get; set; }
}
