using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace GestionProfesoral.Api.Repositorios;

// Abre las conexiones a SQL Server a partir de la configuración.

public class SqlConnectionFactory
{
    private readonly string _cadenaConexion;

    public SqlConnectionFactory(IConfiguration configuracion)
    {
        _cadenaConexion = configuracion.GetConnectionString("GestionProfesoral") ?? "";

        // Falla temprano y con mensaje útil si alguien olvidó crear el .env:
        // Program.cs resuelve esta clase en el arranque, así que el aviso se ve
        // en la consola al levantar, no como un 500 misterioso en la primera petición.
        if (string.IsNullOrWhiteSpace(_cadenaConexion))
        {
            throw new InvalidOperationException(
                "Falta la cadena de conexión 'GestionProfesoral'. " +
                "Configúrala en la variable de entorno ConnectionStrings__GestionProfesoral (ver .env.example).");
        }
    }

    // Cada método del repositorio crea SU propia conexión con este método
    // Dapper la abre si está cerrada y la cierra
    // al terminar, por eso no hay que gestionar el ciclo de vida a mano.
    public SqlConnection Crear() => new SqlConnection(_cadenaConexion);
}