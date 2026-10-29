using Microsoft.Data.SqlClient;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios
{
    public class VinculacionDocenteRepositorio : IRepositorioVinculacionDocente
    {
        private readonly SqlConnectionFactory _fabrica;

        public VinculacionDocenteRepositorio(SqlConnectionFactory fabrica)
        {
            _fabrica = fabrica;
        }

        public async Task<(int total, IEnumerable<VinculacionDocente> datos)> ListarAsync(int limite)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var totalCmd = new SqlCommand("SELECT COUNT(*) FROM docente_departamento WHERE activo = 1", conexion);
            var total = (int)await totalCmd.ExecuteScalarAsync();

            var cmd = new SqlCommand(@"SELECT docente, programa, dedicacion, modalidad, fecha_ingreso, fecha_salida, activo
                                        FROM docente_departamento 
                                        WHERE activo = 1 
                                        ORDER BY docente, programa
                                        OFFSET 0 ROWS FETCH NEXT @limite ROWS ONLY", conexion);
            cmd.Parameters.AddWithValue("@limite", limite);

            var lista = new List<VinculacionDocente>();
            using var lector = await cmd.ExecuteReaderAsync();
            while (await lector.ReadAsync())
            {
                lista.Add(Mapear(lector));
            }
            return (total, lista);
        }

        public async Task<VinculacionDocente?> ObtenerAsync(int docente, int programa)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand(@"SELECT docente, programa, dedicacion, modalidad, fecha_ingreso, fecha_salida, activo
                                        FROM docente_departamento 
                                        WHERE docente = @docente AND programa = @programa AND activo = 1", conexion);
            cmd.Parameters.AddWithValue("@docente", docente);
            cmd.Parameters.AddWithValue("@programa", programa);

            using var lector = await cmd.ExecuteReaderAsync();
            if (await lector.ReadAsync())
            {
                return Mapear(lector);
            }
            return null;
        }

        public async Task<bool> ExisteParejaAsync(int docente, int programa)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();
            var cmd = new SqlCommand("SELECT COUNT(*) FROM docente_departamento WHERE docente = @docente AND programa = @programa AND activo = 1", conexion);
            cmd.Parameters.AddWithValue("@docente", docente);
            cmd.Parameters.AddWithValue("@programa", programa);
            return (int)await cmd.ExecuteScalarAsync() > 0;
        }

        public async Task<bool> ExisteParejaActivaORetiradaAsync(int docente, int programa)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();
            var cmd = new SqlCommand("SELECT COUNT(*) FROM docente_departamento WHERE docente = @docente AND programa = @programa", conexion);
            cmd.Parameters.AddWithValue("@docente", docente);
            cmd.Parameters.AddWithValue("@programa", programa);
            return (int)await cmd.ExecuteScalarAsync() > 0;
        }

        public async Task<int> CrearAsync(VinculacionDocente vinculacion)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand(@"INSERT INTO docente_departamento (docente, programa, dedicacion, modalidad, fecha_ingreso, fecha_salida, activo)
                                      VALUES (@docente, @programa, @dedicacion, @modalidad, @fecha_ingreso, @fecha_salida, 1)", conexion);
            cmd.Parameters.AddWithValue("@docente", vinculacion.Docente);
            cmd.Parameters.AddWithValue("@programa", vinculacion.Programa);
            cmd.Parameters.AddWithValue("@dedicacion", vinculacion.Dedicacion);
            cmd.Parameters.AddWithValue("@modalidad", vinculacion.Modalidad);
            cmd.Parameters.AddWithValue("@fecha_ingreso", DateTime.Parse(vinculacion.FechaIngreso));
            cmd.Parameters.AddWithValue("@fecha_salida", string.IsNullOrEmpty(vinculacion.FechaSalida) ? DBNull.Value : DateTime.Parse(vinculacion.FechaSalida));
            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> ReemplazarAsync(VinculacionDocente vinculacion)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand(@"UPDATE docente_departamento SET dedicacion=@dedicacion, modalidad=@modalidad, 
                                                                       fecha_ingreso=@fecha_ingreso, fecha_salida=@fecha_salida
                                      WHERE docente=@docente AND programa=@programa AND activo=1", conexion);
            cmd.Parameters.AddWithValue("@docente", vinculacion.Docente);
            cmd.Parameters.AddWithValue("@programa", vinculacion.Programa);
            cmd.Parameters.AddWithValue("@dedicacion", vinculacion.Dedicacion);
            cmd.Parameters.AddWithValue("@modalidad", vinculacion.Modalidad);
            cmd.Parameters.AddWithValue("@fecha_ingreso", DateTime.Parse(vinculacion.FechaIngreso));
            cmd.Parameters.AddWithValue("@fecha_salida", string.IsNullOrEmpty(vinculacion.FechaSalida) ? DBNull.Value : DateTime.Parse(vinculacion.FechaSalida));
            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> ActualizarParcialAsync(VinculacionDocente vinculacion, IReadOnlyCollection<string> campos)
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
                    case "dedicacion": sets.Add("dedicacion=@dedicacion"); cmd.Parameters.AddWithValue("@dedicacion", vinculacion.Dedicacion); break;
                    case "modalidad": sets.Add("modalidad=@modalidad"); cmd.Parameters.AddWithValue("@modalidad", vinculacion.Modalidad); break;
                    case "fechaingreso": sets.Add("fecha_ingreso=@fecha_ingreso"); cmd.Parameters.AddWithValue("@fecha_ingreso", DateTime.Parse(vinculacion.FechaIngreso)); break;
                    case "fechasalida": sets.Add("fecha_salida=@fecha_salida"); cmd.Parameters.AddWithValue("@fecha_salida", string.IsNullOrEmpty(vinculacion.FechaSalida) ? DBNull.Value : DateTime.Parse(vinculacion.FechaSalida)); break;
                }
            }

            if (sets.Count == 0) return 0;
            cmd.CommandText = $"UPDATE docente_departamento SET {string.Join(", ", sets)} WHERE docente=@docente AND programa=@programa AND activo=1";
            cmd.Parameters.AddWithValue("@docente", vinculacion.Docente);
            cmd.Parameters.AddWithValue("@programa", vinculacion.Programa);
            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> RetirarAsync(int docente, int programa)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand("UPDATE docente_departamento SET activo = 0 WHERE docente = @docente AND programa = @programa AND activo = 1", conexion);
            cmd.Parameters.AddWithValue("@docente", docente);
            cmd.Parameters.AddWithValue("@programa", programa);
            return await cmd.ExecuteNonQueryAsync();
        }

        private VinculacionDocente Mapear(SqlDataReader lector)
        {
            return new VinculacionDocente
            {
                Docente = lector.GetInt32(0),
                Programa = lector.GetInt32(1),
                Dedicacion = lector.GetString(2),
                Modalidad = lector.GetString(3),
                FechaIngreso = lector.GetDateTime(4).ToString("yyyy-MM-dd"),
                FechaSalida = lector.IsDBNull(5) ? null : lector.GetDateTime(5).ToString("yyyy-MM-dd"),
                Activo = lector.GetBoolean(6)
            };
        }
    }
}
