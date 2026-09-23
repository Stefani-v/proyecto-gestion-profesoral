namespace GestionProfesoral.Api.Excepciones;

// Se lanza cuando el registro pedido no existe o está retirado (activo = 0).
public class NoEncontradoExcepcion : Exception
{
    // El mensaje que recibe aquí es el que verá el cliente, en español y sin
    // detalles internos de la base de datos.
    public NoEncontradoExcepcion(string mensaje)
        : base(mensaje)
    {
    }
}