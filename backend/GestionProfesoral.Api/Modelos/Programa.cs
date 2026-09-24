namespace GestionProfesoral.Api.Modelos;

// Mapea la tabla `programa` (5_data_model.md).
// Los nombres de columna en snake_case (fecha_inicio) no coinciden con las
// propiedades (FechaInicio), así que el SQL de cada consulta trae el alias
// explícito: "fecha_inicio AS FechaInicio". Dapper solo empareja nombres.
public class Programa
{
    // id INT IDENTITY — lo asigna el sistema (2_spec.md C2).
    public int Id { get; set; }

    // nombre NVARCHAR(200) NOT NULL — obligatorio.
    public string Nombre { get; set; } = "";

    // tipo NVARCHAR(20) NOT NULL — CHECK: pregrado | especializacion | maestria | doctorado.
    public string Tipo { get; set; } = "";

    // nivel NVARCHAR(100) NOT NULL — obligatorio.
    public string Nivel { get; set; } = "";

    // fecha_inicio DATE NOT NULL — obligatoria, formato estricto YYYY-MM-DD.
    public DateOnly FechaInicio { get; set; }

    // fecha_cierre DATE NULL — opcional: un programa activo aún no tiene cierre.
    public DateOnly? FechaCierre { get; set; }

    // cohortes INT NOT NULL DEFAULT 0 — entero >= 0.
    public int Cohortes { get; set; }

    // graduados INT NOT NULL DEFAULT 0 — entero >= 0.
    public int Graduados { get; set; }

    // ciudad NVARCHAR(100) NOT NULL — obligatorio.
    public string Ciudad { get; set; } = "";

    // facultad NVARCHAR(150) NOT NULL — obligatorio.
    public string Facultad { get; set; } = "";

    // activo BIT NOT NULL DEFAULT 1 — borrado LÓGICO (Artículo 4).
    // Nunca es editable desde el cliente: solo lo cambia el endpoint de retirar.
    public bool Activo { get; set; }
}
