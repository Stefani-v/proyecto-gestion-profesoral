namespace GestionProfesoral.Api.Peticiones;

// Una fila del POST anidado /api/docentes/{cedula}/estudios-realizados.
// NO tiene `docente`: el de la URL manda y no se acepta en el body
// (6_contracts.md, sección 3).
public class CrearEstudioRealizadoFilaPeticion : EstudioRealizadoCamposPeticion
{
}
