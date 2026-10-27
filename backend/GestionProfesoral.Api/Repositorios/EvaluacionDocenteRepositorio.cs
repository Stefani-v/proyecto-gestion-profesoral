using Microsoft.Data.SqlClient;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios
{
    public class EvaluacionDocenteRepositorio : IRepositorioEvaluacionDocente
    {
        private readonly SqlConnectionFactory _fabrica;

        public EvaluacionDocenteRepositorio(SqlConnectionFactory fabrica)
        {
            _fabrica = fabrica;
        }

        public async Task<(int total, IEnumerable<EvaluacionDocente> datos)> ListarAsync(int limite)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var totalCmd = new SqlCommand("SELECT COUNT(*) FROM evaluacion_docente WHERE activo = 1", conexion);
            var total = (int)await totalCmd.ExecuteScalarAsync();

            var cmd = new SqlCommand(@"SELECT id, calificacion, semestre, docente, activo
                                        FROM evaluacion_docente 
                                        WHERE activo = 1 
                                        ORDER BY id
                                        OFFSET 0 ROWS FETCH NEXT @limite ROWS ONLY", conexion);
            cmd.Parameters.AddWithValue("@limite", limite);

            var lista = new List<EvaluacionDocente>();
            using var lector = await cmd.ExecuteReaderAsync();
            while (await lector.ReadAsync())
            {
                lista.Add(Mapear(lector));
            }
            return (total, lista);
        }

        public async Task<EvaluacionDocente?> ObtenerPorIdAsync(int id)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand(@"SELECT id, calificacion, semestre, docente, activo
                                        FROM evaluacion_docente 
                                        WHERE id = @id AND activo = 1", conexion);
            cmd.Parameters.AddWithValue("@id", id);

            using var lector = await cmd.ExecuteReaderAsync();
            if (await lector.ReadAsync())
            {
                return Mapear(lector);
            }
            return null;
        }

        public async Task<int> CrearAsync(EvaluacionDocente evaluacion)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand(@"INSERT INTO evaluacion_docente (calificacion, semestre, docente, activo)
                                      OUTPUT INSERTED.id
                                      VALUES (@calificacion, @semestre, @docente, 1)", conexion);
            cmd.Parameters.AddWithValue("@calificacion", evaluacion.Calificacion);
            cmd.Parameters.AddWithValue("@semestre", evaluacion.Semestre);
            cmd.Parameters.AddWithValue("@docente", evaluacion.Docente);
            return (int)await cmd.ExecuteScalarAsync();
        }

        public async Task<int> ReemplazarAsync(EvaluacionDocente evaluacion)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand(@"UPDATE evaluacion_docente SET calificacion=@calificacion, semestre=@semestre, docente=@docente
                                      WHERE id=@id AND activo=1", conexion);
            cmd.Parameters.AddWithValue("@id", evaluacion.Id);
            cmd.Parameters.AddWithValue("@calificacion", evaluacion.Calificacion);
            cmd.Parameters.AddWithValue("@semestre", evaluacion.Semestre);
            cmd.Parameters.AddWithValue("@docente", evaluacion.Docente);
            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> ActualizarParcialAsync(EvaluacionDocente evaluacion, IReadOnlyCollection<string> campos)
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
                    case "calificacion": sets.Add("calificacion=@calificacion"); cmd.Parameters.AddWithValue("@calificacion", evaluacion.Calificacion); break;
                    case "semestre": sets.Add("semestre=@semestre"); cmd.Parameters.AddWithValue("@semestre", evaluacion.Semestre); break;
                    case "docente": sets.Add("docente=@docente"); cmd.Parameters.AddWithValue("@docente", evaluacion.Docente); break;
                }
            }

            if (sets.Count == 0) return 0;
            cmd.CommandText = $"UPDATE evaluacion_docente SET {string.Join(", ", sets)} WHERE id=@id AND activo=1";
            cmd.Parameters.AddWithValue("@id", evaluacion.Id);
            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> RetirarAsync(int id)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand("UPDATE evaluacion_docente SET activo = 0 WHERE id = @id AND activo = 1", conexion);
            cmd.Parameters.AddWithValue("@id", id);
            return await cmd.ExecuteNonQueryAsync();
        }

        private EvaluacionDocente Mapear(SqlDataReader lector)
        {
            return new EvaluacionDocente
            {
                Id = lector.GetInt32(0),
                Calificacion = lector.GetFloat(1),
                Semestre = lector.GetString(2),
                Docente = lector.GetInt32(3),
                Activo = lector.GetBoolean(4)
            };
        }
    }
}
