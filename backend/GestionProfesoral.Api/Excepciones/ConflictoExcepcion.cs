namespace GestionProfesoral.Api.Excepciones;

// Se lanza cuando el identificador natural ya está ocupado — activo o retirado
public class ConflictoExcepcion : Exception
{
    public ConflictoExcepcion(string mensaje)
        : base(mensaje)
    {
    }
}