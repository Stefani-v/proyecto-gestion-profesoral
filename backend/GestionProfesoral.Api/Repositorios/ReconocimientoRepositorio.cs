using Microsoft.Data.SqlClient;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios
{
    public class ReconocimientoRepositorio : IRepositorioReconocimiento
    {
        private readonly SqlConnectionFactory _fabrica;

        public ReconocimientoRepositorio(SqlConnectionFactory fabrica)
        {
            _fabrica = fabrica;
        }

        public async Task<(int total, IEnumerable<Reconocimiento> datos)> ListarAsync(int limite)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var totalCmd = new SqlCommand("SELECT COUNT(*) FROM reconocimiento WHERE activo = 1", conexion);
            var total = (int)await totalCmd.ExecuteScalarAsync();

            var cmd = new SqlCommand(@"SELECT id, tipo, fecha, institucion, nombre, ambito, docente, activo
                                        FROM reconocimiento 
                                        WHERE activo = 1 
                                        ORDER BY id
                                        OFFSET 0 ROWS FETCH NEXT @limite ROWS ONLY", conexion);
            cmd.Parameters.AddWithValue("@limite", limite);

            var lista = new List<Reconocimiento>();
            using var lector = await cmd.ExecuteReaderAsync();
            while (await lector.ReadAsync())
            {
                lista.Add(Mapear(lector));
            }
            return (total, lista);
        }

        public async Task<Reconocimiento?> ObtenerPorIdAsync(int id)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand(@"SELECT id, tipo, fecha, institucion, nombre, ambito, docente, activo
                                        FROM reconocimiento 
                                        WHERE id = @id AND activo = 1", conexion);
            cmd.Parameters.AddWithValue("@id", id);

            using var lector = await cmd.ExecuteReaderAsync();
            if (await lector.ReadAsync())
            {
                return Mapear(lector);
            }
            return null;
        }

        public async Task<int> CrearAsync(Reconocimiento reconocimiento)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand(@"INSERT INTO reconocimiento (tipo, fecha, institucion, nombre, ambito, docente, activo)
                                      OUTPUT INSERTED.id
                                      VALUES (@tipo, @fecha, @institucion, @nombre, @ambito, @docente, 1)", conexion);
            cmd.Parameters.AddWithValue("@tipo", reconocimiento.Tipo);
            cmd.Parameters.AddWithValue("@fecha", DateTime.Parse(reconocimiento.Fecha));
            cmd.Parameters.AddWithValue("@institucion", reconocimiento.Institucion);
            cmd.Parameters.AddWithValue("@nombre", reconocimiento.Nombre);
            cmd.Parameters.AddWithValue("@ambito", reconocimiento.Ambito);
            cmd.Parameters.AddWithValue("@docente", reconocimiento.Docente);
            return (int)await cmd.ExecuteScalarAsync();
        }

        public async Task<int> ReemplazarAsync(Reconocimiento reconocimiento)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand(@"UPDATE reconocimiento SET tipo=@tipo, fecha=@fecha, institucion=@institucion, 
                                                                nombre=@nombre, ambito=@ambito, docente=@docente
                                      WHERE id=@id AND activo=1", conexion);
            cmd.Parameters.AddWithValue("@id", reconocimiento.Id);
            cmd.Parameters.AddWithValue("@tipo", reconocimiento.Tipo);
            cmd.Parameters.AddWithValue("@fecha", DateTime.Parse(reconocimiento.Fecha));
            cmd.Parameters.AddWithValue("@institucion", reconocimiento.Institucion);
            cmd.Parameters.AddWithValue("@nombre", reconocimiento.Nombre);
            cmd.Parameters.AddWithValue("@ambito", reconocimiento.Ambito);
            cmd.Parameters.AddWithValue("@docente", reconocimiento.Docente);
            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> ActualizarParcialAsync(Reconocimiento reconocimiento, IReadOnlyCollection<string> campos)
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
                    case "tipo": sets.Add("tipo=@tipo"); cmd.Parameters.AddWithValue("@tipo", reconocimiento.Tipo); break;
                    case "fecha": sets.Add("fecha=@fecha"); cmd.Parameters.AddWithValue("@fecha", DateTime.Parse(reconocimiento.Fecha)); break;
                    case "institucion": sets.Add("institucion=@institucion"); cmd.Parameters.AddWithValue("@institucion", reconocimiento.Institucion); break;
                    case "nombre": sets.Add("nombre=@nombre"); cmd.Parameters.AddWithValue("@nombre", reconocimiento.Nombre); break;
                    case "ambito": sets.Add("ambito=@ambito"); cmd.Parameters.AddWithValue("@ambito", reconocimiento.Ambito); break;
                    case "docente": sets.Add("docente=@docente"); cmd.Parameters.AddWithValue("@docente", reconocimiento.Docente); break;
                }
            }

            if (sets.Count == 0) return 0;
            cmd.CommandText = $"UPDATE reconocimiento SET {string.Join(", ", sets)} WHERE id=@id AND activo=1";
            cmd.Parameters.AddWithValue("@id", reconocimiento.Id);
            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> RetirarAsync(int id)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand("UPDATE reconocimiento SET activo = 0 WHERE id = @id AND activo = 1", conexion);
            cmd.Parameters.AddWithValue("@id", id);
            return await cmd.ExecuteNonQueryAsync();
        }

        private Reconocimiento Mapear(SqlDataReader lector)
        {
            return new Reconocimiento
            {
                Id = lector.GetInt32(0),
                Tipo = lector.GetString(1),
                Fecha = lector.GetDateTime(2).ToString("yyyy-MM-dd"),
                Institucion = lector.GetString(3),
                Nombre = lector.GetString(4),
                Ambito = lector.GetString(5),
                Docente = lector.GetInt32(6),
                Activo = lector.GetBoolean(7)
            };
        }
    }
}
