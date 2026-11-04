namespace GestionProfesoral.Api.Peticiones;

// Body del POST anidado /api/docentes/{cedula}/evaluaciones-docente.
// "filas" vacío o ausente → 422; una fila inválida → 422 y no se guarda ninguna.
public class CrearEvaluacionesDocenteLotePeticion
{
    public List<CrearEvaluacionDocenteFilaPeticion>? Filas { get; set; }
}

// Una fila del lote. NO tiene `docente`: el de la URL manda y no se acepta
// en el body (6_contracts.md, sección 3).
public class CrearEvaluacionDocenteFilaPeticion
{
    public double? Calificacion { get; set; }
    public string? Semestre { get; set; }
}
