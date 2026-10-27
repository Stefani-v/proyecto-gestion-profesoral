using System.Data;
using Microsoft.Data.SqlClient;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios
{
    public interface IRepositorioDocente
    {
        Task<IEnumerable<Docente>> ListarAsync();
        Task<Docente?> ObtenerPorIdAsync(int id);
        Task<bool> ExisteCedulaAsync(string cedula, int? excluirId = null);
        Task<int> CrearAsync(Docente docente);
    }

    public class DocenteRepositorio : IRepositorioDocente
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public DocenteRepositorio(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<Docente>> ListarAsync()
        {
            using var conexion = _connectionFactory.CrearConexion();
            // Borrado lógico: solo activos
            var comando = new SqlCommand("SELECT id, nombre, cedula, email, activo FROM docente WHERE activo = 1", conexion);
            using var lector = await comando.ExecuteReaderAsync();
            var lista = new List<Docente>();
            while (await lector.ReadAsync())
            {
                lista.Add(new Docente
                {
                    Id = lector.GetInt32(0),
                    Nombre = lector.GetString(1),
                    Cedula = lector.GetString(2),
                    Email = lector.GetString(3),
                    Activo = lector.GetBoolean(4)
                });
            }
            return lista;
        }

        public async Task<Docente?> ObtenerPorIdAsync(int id)
        {
            using var conexion = _connectionFactory.CrearConexion();
            var comando = new SqlCommand("SELECT id, nombre, cedula, email, activo FROM docente WHERE id = @id AND activo = 1", conexion);
            comando.Parameters.AddWithValue("@id", id);
            using var lector = await comando.ExecuteReaderAsync();
            if (await lector.ReadAsync())
            {
                return new Docente
                {
                    Id = lector.GetInt32(0),
                    Nombre = lector.GetString(1),
                    Cedula = lector.GetString(2),
                    Email = lector.GetString(3),
                    Activo = lector.GetBoolean(4)
                };
            }
            return null;
        }

        public async Task<bool> ExisteCedulaAsync(string cedula, int? excluirId = null)
        {
            using var conexion = _connectionFactory.CrearConexion();
            string query = "SELECT COUNT(1) FROM docente WHERE cedula = @cedula AND activo = 1";
            if (excluirId.HasValue) query += " AND id <> @excluirId";

            var comando = new SqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@cedula", cedula);
            if (excluirId.HasValue) comando.Parameters.AddWithValue("@excluirId", excluirId.Value);

            int count = (int)await comando.ExecuteScalarAsync();
            return count > 0;
        }

        public async Task<int> CrearAsync(Docente docente)
        {
            using var conexion = _connectionFactory.CrearConexion();
            var comando = new SqlCommand("INSERT INTO docente (nombre, cedula, email, activo) OUTPUT INSERTED.id VALUES (@nombre, @cedula, @email, 1)", conexion);
            comando.Parameters.AddWithValue("@nombre", docente.Nombre);
            comando.Parameters.AddWithValue("@cedula", docente.Cedula);
            comando.Parameters.AddWithValue("@email", docente.Email);
            return (int)await comando.ExecuteScalarAsync();
        }
    }
}
