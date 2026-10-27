using Microsoft.Data.SqlClient;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios
{
    public class InteresFuturoRepositorio : IRepositorioInteresFuturo
    {
        private readonly SqlConnectionFactory _fabrica;

        public InteresFuturoRepositorio(SqlConnectionFactory fabrica)
        {
            _fabrica = fabrica;
        }

        public async Task<(int total, IEnumerable<InteresFuturo> datos)> ListarAsync(int limite)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var totalCmd = new SqlCommand("SELECT COUNT(*) FROM intereses_futuros WHERE activo = 1", conexion);
            var total = (int)await totalCmd.ExecuteScalarAsync();

            var cmd = new SqlCommand(@"SELECT docente, termino_clave, activo
                                        FROM intereses_futuros 
                                        WHERE activo = 1 
                                        ORDER BY docente, termino_clave
                                        OFFSET 0 ROWS FETCH NEXT @limite ROWS ONLY", conexion);
            cmd.Parameters.AddWithValue("@limite", limite);

            var lista = new List<InteresFuturo>();
            using var lector = await cmd.ExecuteReaderAsync();
            while (await lector.ReadAsync())
            {
                lista.Add(new InteresFuturo
                {
                    Docente = lector.GetInt32(0),
                    TerminoClave = lector.GetString(1),
                    Activo = lector.GetBoolean(2)
                });
            }
            return (total, lista);
        }

        public async Task<bool> ExisteParejaAsync(int docente, string terminoClave)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();
            var cmd = new SqlCommand("SELECT COUNT(*) FROM intereses_futuros WHERE docente = @docente AND termino_clave = @termino_clave AND activo = 1", conexion);
            cmd.Parameters.AddWithValue("@docente", docente);
            cmd.Parameters.AddWithValue("@termino_clave", terminoClave);
            return (int)await cmd.ExecuteScalarAsync() > 0;
        }

        public async Task<bool> ExisteParejaActivaORetiradaAsync(int docente, string terminoClave)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();
            var cmd = new SqlCommand("SELECT COUNT(*) FROM intereses_futuros WHERE docente = @docente AND termino_clave = @termino_clave", conexion);
            cmd.Parameters.AddWithValue("@docente", docente);
            cmd.Parameters.AddWithValue("@termino_clave", terminoClave);
            return (int)await cmd.ExecuteScalarAsync() > 0;
        }

        public async Task<int> CrearAsync(InteresFuturo interes)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand(@"INSERT INTO intereses_futuros (docente, termino_clave, activo)
                                      VALUES (@docente, @termino_clave, 1)", conexion);
            cmd.Parameters.AddWithValue("@docente", interes.Docente);
            cmd.Parameters.AddWithValue("@termino_clave", interes.TerminoClave);
            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> RetirarAsync(int docente, string terminoClave)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand("UPDATE intereses_futuros SET activo = 0 WHERE docente = @docente AND termino_clave = @termino_clave AND activo = 1", conexion);
            cmd.Parameters.AddWithValue("@docente", docente);
            cmd.Parameters.AddWithValue("@termino_clave", terminoClave);
            return await cmd.ExecuteNonQueryAsync();
        }
    }
}
