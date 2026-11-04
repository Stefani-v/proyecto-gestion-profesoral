namespace GestionProfesoral.Api.Peticiones;

// Body del POST anidado /api/docentes/{cedula}/reconocimientos.
// "filas" vacío o ausente → 422; una fila inválida → 422 y no se guarda ninguna.
public class CrearReconocimientosLotePeticion
{
    public List<CrearReconocimientoFilaPeticion>? Filas { get; set; }
}

// Una fila del lote. NO tiene `docente`: el de la URL manda y no se acepta
// en el body (6_contracts.md, sección 3).
public class CrearReconocimientoFilaPeticion
{
    public string? Tipo { get; set; }
    public string? Fecha { get; set; }
    public string? Institucion { get; set; }
    public string? Nombre { get; set; }
    public string? Ambito { get; set; }
}
