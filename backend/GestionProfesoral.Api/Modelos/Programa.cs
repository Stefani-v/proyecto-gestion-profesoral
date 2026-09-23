namespace GestionProfesoral.Api.Modelos;

// Mapea la tabla 'programa'.
// Los nombres de columna en snake_case (fecha_inicio) no coinciden con las
// propiedades (FechaInicio), así que el SQL de cada consulta trae el alias
// explícito: "fecha_inicio AS FechaInicio". Dapper solo empareja nombres.
public class Programa
{
    public int Id { get; set; }

    public string Nombre { get; set; } = "";

    public string Tipo { get; set; } = "";

    public string Nivel { get; set; } = "";

    public DateOnly FechaInicio { get; set; }

    public DateOnly? FechaCierre { get; set; }

    public int Cohortes { get; set; }

    public int Graduados { get; set; }

    public string Ciudad { get; set; } = "";

    public string Facultad { get; set; } = "";

    // activo BIT NOT NULL DEFAULT 1 — borrado LÓGICO.
    // Nunca es editable desde el cliente: solo lo cambia el endpoint de retirar.
    public bool Activo { get; set; }
}