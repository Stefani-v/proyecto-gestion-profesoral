using Microsoft.Data.SqlClient;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios
{
    public class RedDocenteRepositorio : IRepositorioRedDocente
    {
        private readonly SqlConnectionFactory _fabrica;

        public RedDocenteRepositorio(SqlConnectionFactory fabrica)
        {
            _fabrica = fabrica;
        }

        public async Task<(int total, IEnumerable<RedDocente> datos)> ListarAsync(int limite)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var totalCmd = new SqlCommand("SELECT COUNT(*) FROM red_docente WHERE activo = 1", conexion);
            var total = (int)await totalCmd.ExecuteScalarAsync();

            var cmd = new SqlCommand(@"SELECT red, docente, fecha_inicio, fecha_fin, act_destacadas, activo
                                        FROM red_docente 
                                        WHERE activo = 1 
                                        ORDER BY red, docente
                                        OFFSET 0 ROWS FETCH NEXT @limite ROWS ONLY", conexion);
            cmd.Parameters.AddWithValue("@limite", limite);

            var lista = new List<RedDocente>();
            using var lector = await cmd.ExecuteReaderAsync();
            while (await lector.ReadAsync())
            {
                lista.Add(Mapear(lector));
            }
            return (total, lista);
        }

        public async Task<RedDocente?> ObtenerAsync(int red, int docente)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand(@"SELECT red, docente, fecha_inicio, fecha_fin, act_destacadas, activo
                                        FROM red_docente 
                                        WHERE red = @red AND docente = @docente AND activo = 1", conexion);
            cmd.Parameters.AddWithValue("@red", red);
            cmd.Parameters.AddWithValue("@docente", docente);

            using var lector = await cmd.ExecuteReaderAsync();
            if (await lector.ReadAsync())
            {
                return Mapear(lector);
            }
            return null;
        }

        public async Task<bool> ExisteParejaActivaORetiradaAsync(int red, int docente)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();
            var cmd = new SqlCommand("SELECT COUNT(*) FROM red_docente WHERE red = @red AND docente = @docente", conexion);
            cmd.Parameters.AddWithValue("@red", red);
            cmd.Parameters.AddWithValue("@docente", docente);
            return (int)await cmd.ExecuteScalarAsync() > 0;
        }

        public async Task<int> CrearAsync(RedDocente redDocente)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand(@"INSERT INTO red_docente (red, docente, fecha_inicio, fecha_fin, act_destacadas, activo)
                                      VALUES (@red, @docente, @fecha_inicio, @fecha_fin, @act_destacadas, 1)", conexion);
            cmd.Parameters.AddWithValue("@red", redDocente.Red);
            cmd.Parameters.AddWithValue("@docente", redDocente.Docente);
            cmd.Parameters.AddWithValue("@fecha_inicio", DateTime.Parse(redDocente.FechaInicio));
            cmd.Parameters.AddWithValue("@fecha_fin", string.IsNullOrEmpty(redDocente.FechaFin) ? DBNull.Value : DateTime.Parse(redDocente.FechaFin));
            cmd.Parameters.AddWithValue("@act_destacadas", redDocente.ActDestacadas);
            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> ReemplazarAsync(RedDocente redDocente)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand(@"UPDATE red_docente SET fecha_inicio=@fecha_inicio, fecha_fin=@fecha_fin, act_destacadas=@act_destacadas
                                      WHERE red=@red AND docente=@docente AND activo=1", conexion);
            cmd.Parameters.AddWithValue("@red", redDocente.Red);
            cmd.Parameters.AddWithValue("@docente", redDocente.Docente);
            cmd.Parameters.AddWithValue("@fecha_inicio", DateTime.Parse(redDocente.FechaInicio));
            cmd.Parameters.AddWithValue("@fecha_fin", string.IsNullOrEmpty(redDocente.FechaFin) ? DBNull.Value : DateTime.Parse(redDocente.FechaFin));
            cmd.Parameters.AddWithValue("@act_destacadas", redDocente.ActDestacadas);
            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> ActualizarParcialAsync(RedDocente redDocente, IReadOnlyCollection<string> campos)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var sets = new List<string>();
            var cmd = new SqlCommand();
            cmd.Connection = conexion;

            foreach (var campo in campos)
            {
                switch (campo.ToLower())
                {
                    case "fechainicio": sets.Add("fecha_inicio=@fecha_inicio"); cmd.Parameters.AddWithValue("@fecha_inicio", DateTime.Parse(redDocente.FechaInicio)); break;
                    case "fechafin": sets.Add("fecha_fin=@fecha_fin"); cmd.Parameters.AddWithValue("@fecha_fin", string.IsNullOrEmpty(redDocente.FechaFin) ? DBNull.Value : DateTime.Parse(redDocente.FechaFin)); break;
                    case "actdestacadas": sets.Add("act_destacadas=@act_destacadas"); cmd.Parameters.AddWithValue("@act_destacadas", redDocente.ActDestacadas); break;
                }
            }

            if (sets.Count == 0) return 0;
            cmd.CommandText = $"UPDATE red_docente SET {string.Join(", ", sets)} WHERE red=@red AND docente=@docente AND activo=1";
            cmd.Parameters.AddWithValue("@red", redDocente.Red);
            cmd.Parameters.AddWithValue("@docente", redDocente.Docente);
            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> RetirarAsync(int red, int docente)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand("UPDATE red_docente SET activo = 0 WHERE red = @red AND docente = @docente AND activo = 1", conexion);
            cmd.Parameters.AddWithValue("@red", red);
            cmd.Parameters.AddWithValue("@docente", docente);
            return await cmd.ExecuteNonQueryAsync();
        }

        private RedDocente Mapear(SqlDataReader lector)
        {
            return new RedDocente
            {
                Red = lector.GetInt32(0),
                Docente = lector.GetInt32(1),
                FechaInicio = lector.GetDateTime(2).ToString("yyyy-MM-dd"),
                FechaFin = lector.IsDBNull(3) ? null : lector.GetDateTime(3).ToString("yyyy-MM-dd"),
                ActDestacadas = lector.GetString(4),
                Activo = lector.GetBoolean(5)
            };
        }
    }
}
