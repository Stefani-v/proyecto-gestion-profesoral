namespace GestionProfesoral.Api.Peticiones;

// Body del POST anidado: varias filas en un solo envío.
// "filas" vacío o ausente → 422; una fila inválida → 422 y no se guarda ninguna.
public class CrearEstudiosRealizadosLotePeticion
{
    public List<CrearEstudioRealizadoFilaPeticion>? Filas { get; set; }
}
