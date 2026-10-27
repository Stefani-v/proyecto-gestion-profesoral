using Microsoft.Data.SqlClient;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios
{
    public class ExperienciaRepositorio : IRepositorioExperiencia
    {
        private readonly SqlConnectionFactory _fabrica;

        public ExperienciaRepositorio(SqlConnectionFactory fabrica)
        {
            _fabrica = fabrica;
        }

        public async Task<(int total, IEnumerable<Experiencia> datos)> ListarAsync(int limite)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var totalCmd = new SqlCommand("SELECT COUNT(*) FROM experiecia WHERE activo = 1", conexion);
            var total = (int)await totalCmd.ExecuteScalarAsync();

            var cmd = new SqlCommand(@"SELECT id, nombre_cargo, institucion, tipo, fecha_inicio, fecha_fin, docente, activo
                                        FROM experiecia 
                                        WHERE activo = 1 
                                        ORDER BY id
                                        OFFSET 0 ROWS FETCH NEXT @limite ROWS ONLY", conexion);
            cmd.Parameters.AddWithValue("@limite", limite);

            var lista = new List<Experiencia>();
            using var lector = await cmd.ExecuteReaderAsync();
            while (await lector.ReadAsync())
            {
                lista.Add(Mapear(lector));
            }
            return (total, lista);
        }

        public async Task<Experiencia?> ObtenerPorIdAsync(int id)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand(@"SELECT id, nombre_cargo, institucion, tipo, fecha_inicio, fecha_fin, docente, activo
                                        FROM experiecia 
                                        WHERE id = @id AND activo = 1", conexion);
            cmd.Parameters.AddWithValue("@id", id);

            using var lector = await cmd.ExecuteReaderAsync();
            if (await lector.ReadAsync())
            {
                return Mapear(lector);
            }
            return null;
        }

        public async Task<int> CrearAsync(Experiencia experiencia)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand(@"INSERT INTO experiecia (nombre_cargo, institucion, tipo, fecha_inicio, fecha_fin, docente, activo)
                                      OUTPUT INSERTED.id
                                      VALUES (@nombre_cargo, @institucion, @tipo, @fecha_inicio, @fecha_fin, @docente, 1)", conexion);
            cmd.Parameters.AddWithValue("@nombre_cargo", experiencia.NombreCargo);
            cmd.Parameters.AddWithValue("@institucion", experiencia.Institucion);
            cmd.Parameters.AddWithValue("@tipo", experiencia.Tipo);
            cmd.Parameters.AddWithValue("@fecha_inicio", DateTime.Parse(experiencia.FechaInicio));
            cmd.Parameters.AddWithValue("@fecha_fin", string.IsNullOrEmpty(experiencia.FechaFin) ? DBNull.Value : DateTime.Parse(experiencia.FechaFin));
            cmd.Parameters.AddWithValue("@docente", experiencia.Docente);
            return (int)await cmd.ExecuteScalarAsync();
        }

        public async Task<int> ReemplazarAsync(Experiencia experiencia)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand(@"UPDATE experiecia SET nombre_cargo=@nombre_cargo, institucion=@institucion, tipo=@tipo, 
                                                             fecha_inicio=@fecha_inicio, fecha_fin=@fecha_fin, docente=@docente
                                      WHERE id=@id AND activo=1", conexion);
            cmd.Parameters.AddWithValue("@id", experiencia.Id);
            cmd.Parameters.AddWithValue("@nombre_cargo", experiencia.NombreCargo);
            cmd.Parameters.AddWithValue("@institucion", experiencia.Institucion);
            cmd.Parameters.AddWithValue("@tipo", experiencia.Tipo);
            cmd.Parameters.AddWithValue("@fecha_inicio", DateTime.Parse(experiencia.FechaInicio));
            cmd.Parameters.AddWithValue("@fecha_fin", string.IsNullOrEmpty(experiencia.FechaFin) ? DBNull.Value : DateTime.Parse(experiencia.FechaFin));
            cmd.Parameters.AddWithValue("@docente", experiencia.Docente);
            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> ActualizarParcialAsync(Experiencia experiencia, IReadOnlyCollection<string> campos)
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
                    case "nombrecargo": sets.Add("nombre_cargo=@nombre_cargo"); cmd.Parameters.AddWithValue("@nombre_cargo", experiencia.NombreCargo); break;
                    case "institucion": sets.Add("institucion=@institucion"); cmd.Parameters.AddWithValue("@institucion", experiencia.Institucion); break;
                    case "tipo": sets.Add("tipo=@tipo"); cmd.Parameters.AddWithValue("@tipo", experiencia.Tipo); break;
                    case "fechainicio": sets.Add("fecha_inicio=@fecha_inicio"); cmd.Parameters.AddWithValue("@fecha_inicio", DateTime.Parse(experiencia.FechaInicio)); break;
                    case "fechafin": sets.Add("fecha_fin=@fecha_fin"); cmd.Parameters.AddWithValue("@fecha_fin", string.IsNullOrEmpty(experiencia.FechaFin) ? DBNull.Value : DateTime.Parse(experiencia.FechaFin)); break;
                    case "docente": sets.Add("docente=@docente"); cmd.Parameters.AddWithValue("@docente", experiencia.Docente); break;
                }
            }

            if (sets.Count == 0) return 0;
            cmd.CommandText = $"UPDATE experiecia SET {string.Join(", ", sets)} WHERE id=@id AND activo=1";
            cmd.Parameters.AddWithValue("@id", experiencia.Id);
            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> RetirarAsync(int id)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand("UPDATE experiecia SET activo = 0 WHERE id = @id AND activo = 1", conexion);
            cmd.Parameters.AddWithValue("@id", id);
            return await cmd.ExecuteNonQueryAsync();
        }

        private Experiencia Mapear(SqlDataReader lector)
        {
            return new Experiencia
            {
                Id = lector.GetInt32(0),
                NombreCargo = lector.GetString(1),
                Institucion = lector.GetString(2),
                Tipo = lector.GetString(3),
                FechaInicio = lector.GetDateTime(4).ToString("yyyy-MM-dd"),
                FechaFin = lector.IsDBNull(5) ? null : lector.GetDateTime(5).ToString("yyyy-MM-dd"),
                Docente = lector.GetInt32(6),
                Activo = lector.GetBoolean(7)
            };
        }
    }
}
