namespace GestionProfesoral.Api.Excepciones;

// Se lanza cuando el identificador natural ya está ocupado — activo o retirado
// (2_spec.md C3 y D-v1-11). El Middleware la traduce a HTTP 409 con
// {error: "conflicto", mensaje} (Artículo 9).
public class ConflictoExcepcion : Exception
{
    public ConflictoExcepcion(string mensaje)
        : base(mensaje)
    {
    }
}
