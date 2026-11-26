using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Excepciones;

// Se lanza cuando las credenciales o el token no identifican a un usuario
// válido. El Middleware la traduce a HTTP 401 con WWW-Authenticate: Bearer
// y el sobre {error: "no_autenticado", mensaje}.
public class NoAutenticadoExcepcion : Exception
{
    public NoAutenticadoExcepcion(string mensaje) : base(mensaje) { }
}
