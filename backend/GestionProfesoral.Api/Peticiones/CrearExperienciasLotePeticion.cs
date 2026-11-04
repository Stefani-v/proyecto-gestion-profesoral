namespace GestionProfesoral.Api.Peticiones;

// Body del POST anidado /api/docentes/{cedula}/experiencias.
// "filas" vacío o ausente → 422; una fila inválida → 422 y no se guarda ninguna.
public class CrearExperienciasLotePeticion
{
    public List<CrearExperienciaFilaPeticion>? Filas { get; set; }
}

// Una fila del lote. NO tiene `docente`: el de la URL manda y no se acepta
// en el body (6_contracts.md, sección 3).
public class CrearExperienciaFilaPeticion
{
    public string? NombreCargo { get; set; }
    public string? Institucion { get; set; }
    public string? Tipo { get; set; }
    public string? FechaInicio { get; set; }
    public string? FechaFin { get; set; }
}
