namespace GestionProfesoral.Api.Modelos;

// Mapea la tabla `estudios_realizados` (5_data_model.md).
// Los nombres de columna en snake_case no coinciden con las propiedades, así
// que cada SP trae el alias explícito: "ins_acreditada AS insAcreditada",
// "perfil_egresado AS perfilEgresado". Dapper solo empareja nombres.
public class EstudioRealizado
{
    // id INT IDENTITY — lo asigna la base (C2).
    public int Id { get; set; }

    // titulo VARCHAR(45) NOT NULL — obligatorio.
    public string Titulo { get; set; } = "";

    // universidad VARCHAR(50) NOT NULL — obligatoria.
    public string Universidad { get; set; } = "";

    // fecha DATE NOT NULL — obligatoria, formato estricto YYYY-MM-DD.
    public DateOnly Fecha { get; set; }

    // tipo VARCHAR(45) NOT NULL — obligatorio; pregrado | especializacion |
    // maestria | doctorado.
    public string Tipo { get; set; } = "";

    // ciudad VARCHAR(45) NOT NULL — obligatoria.
    public string Ciudad { get; set; } = "";

    // docente INT NOT NULL — FK a docente(cedula); el padre lo valida la API
    // (409) o, mientras esa capa no exista, el propio motor al insertar.
    public int Docente { get; set; }

    // ins_acreditada TINYINT NOT NULL — booleano (0/1) en la base; la API lo
    // expone como true/false (5_data_model.md).
    public bool InsAcreditada { get; set; }

    // metodologia VARCHAR(45) NOT NULL — obligatoria.
    public string Metodologia { get; set; } = "";

    // perfil_egresado VARCHAR(MAX) NOT NULL — obligatorio.
    public string PerfilEgresado { get; set; } = "";

    // pais VARCHAR(45) NOT NULL — obligatorio.
    public string Pais { get; set; } = "";

    // activo BIT NOT NULL DEFAULT 1 — borrado LÓGICO (Artículo 4).
    // Nunca es editable desde el cliente: solo lo mueve el DELETE.
    public bool Activo { get; set; }
}
