using System.Data;
using Microsoft.Data.SqlClient;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios
{
    public class DocenteRepositorio : IRepositorioDocente
    {
        private readonly SqlConnectionFactory _fabrica;

        public DocenteRepositorio(SqlConnectionFactory fabrica)
        {
            _fabrica = fabrica;
        }

        public async Task<(int total, IEnumerable<Docente> datos)> ListarAsync(int limite)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var totalCmd = new SqlCommand("SELECT COUNT(*) FROM docente WHERE activo = 1", conexion);
            var total = (int)await totalCmd.ExecuteScalarAsync();

            var cmd = new SqlCommand(@"SELECT cedula, nombres, apellidos, genero, cargo, fecha_nacimiento, correo, telefono, url_cvlac, 
                                               fecha_actualizacion, escalafon, perfil, cat_minciencia, conv_minciencia, nacionalidad,
                                               linea_investigacion_principal, total_estudios, activo
                                        FROM docente 
                                        WHERE activo = 1 
                                        ORDER BY cedula 
                                        OFFSET 0 ROWS FETCH NEXT @limite ROWS ONLY", conexion);
            cmd.Parameters.AddWithValue("@limite", limite);

            var lista = new List<Docente>();
            using var lector = await cmd.ExecuteReaderAsync();
            while (await lector.ReadAsync())
            {
                lista.Add(Mapear(lector));
            }

            return (total, lista);
        }

        public async Task<Docente?> ObtenerPorCedulaAsync(int cedula)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand(@"SELECT cedula, nombres, apellidos, genero, cargo, fecha_nacimiento, correo, telefono, url_cvlac, 
                                               fecha_actualizacion, escalafon, perfil, cat_minciencia, conv_minciencia, nacionalidad,
                                               linea_investigacion_principal, total_estudios, activo
                                        FROM docente 
                                        WHERE cedula = @cedula AND activo = 1", conexion);
            cmd.Parameters.AddWithValue("@cedula", cedula);

            using var lector = await cmd.ExecuteReaderAsync();
            if (await lector.ReadAsync())
            {
                return Mapear(lector);
            }
            return null;
        }

        public async Task<bool> ExisteCedulaActivaORetiradaAsync(int cedula)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand("SELECT COUNT(*) FROM docente WHERE cedula = @cedula", conexion);
            cmd.Parameters.AddWithValue("@cedula", cedula);
            var count = (int)await cmd.ExecuteScalarAsync();
            return count > 0;
        }

        public async Task<int> CrearAsync(Docente docente)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand(@"INSERT INTO docente (cedula, nombres, apellidos, genero, cargo, fecha_nacimiento, correo, telefono, url_cvlac, 
                                                                      fecha_actualizacion, escalafon, perfil, cat_minciencia, conv_minciencia, nacionalidad,
                                                                      linea_investigacion_principal, total_estudios, activo)
                                      VALUES (@cedula, @nombres, @apellidos, @genero, @cargo, @fecha_nacimiento, @correo, @telefono, @url_cvlac,
                                              @fecha_actualizacion, @escalafon, @perfil, @cat_minciencia, @conv_minciencia, @nacionalidad,
                                              @linea_investigacion_principal, 0, 1)", conexion);

            cmd.Parameters.AddWithValue("@cedula", docente.Cedula);
            cmd.Parameters.AddWithValue("@nombres", docente.Nombres);
            cmd.Parameters.AddWithValue("@apellidos", docente.Apellidos);
            cmd.Parameters.AddWithValue("@genero", docente.Genero);
            cmd.Parameters.AddWithValue("@cargo", docente.Cargo);
            cmd.Parameters.AddWithValue("@fecha_nacimiento", DateTime.Parse(docente.FechaNacimiento));
            cmd.Parameters.AddWithValue("@correo", docente.Correo);
            cmd.Parameters.AddWithValue("@telefono", docente.Telefono);
            cmd.Parameters.AddWithValue("@url_cvlac", docente.UrlCvlac);
            cmd.Parameters.AddWithValue("@fecha_actualizacion", DateTime.Parse(docente.FechaActualizacion));
            cmd.Parameters.AddWithValue("@escalafon", docente.Escalafon);
            cmd.Parameters.AddWithValue("@perfil", docente.Perfil);
            cmd.Parameters.AddWithValue("@cat_minciencia", (object?)docente.CatMinciencia ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@conv_minciencia", docente.ConvMinciencia);
            cmd.Parameters.AddWithValue("@nacionalidad", docente.Nacionalidad);
            cmd.Parameters.AddWithValue("@linea_investigacion_principal", (object?)docente.LineaInvestigacionPrincipal ?? DBNull.Value);

            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> ReemplazarAsync(Docente docente)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand(@"UPDATE docente SET nombres=@nombres, apellidos=@apellidos, genero=@genero, cargo=@cargo, 
                                                             fecha_nacimiento=@fecha_nacimiento, correo=@correo, telefono=@telefono, 
                                                             url_cvlac=@url_cvlac, fecha_actualizacion=@fecha_actualizacion, 
                                                             escalafon=@escalafon, perfil=@perfil, cat_minciencia=@cat_minciencia, 
                                                             conv_minciencia=@conv_minciencia, nacionalidad=@nacionalidad, 
                                                             linea_investigacion_principal=@linea_investigacion_principal 
                                      WHERE cedula=@cedula AND activo=1", conexion);

            cmd.Parameters.AddWithValue("@cedula", docente.Cedula);
            cmd.Parameters.AddWithValue("@nombres", docente.Nombres);
            cmd.Parameters.AddWithValue("@apellidos", docente.Apellidos);
            cmd.Parameters.AddWithValue("@genero", docente.Genero);
            cmd.Parameters.AddWithValue("@cargo", docente.Cargo);
            cmd.Parameters.AddWithValue("@fecha_nacimiento", DateTime.Parse(docente.FechaNacimiento));
            cmd.Parameters.AddWithValue("@correo", docente.Correo);
            cmd.Parameters.AddWithValue("@telefono", docente.Telefono);
            cmd.Parameters.AddWithValue("@url_cvlac", docente.UrlCvlac);
            cmd.Parameters.AddWithValue("@fecha_actualizacion", DateTime.Parse(docente.FechaActualizacion));
            cmd.Parameters.AddWithValue("@escalafon", docente.Escalafon);
            cmd.Parameters.AddWithValue("@perfil", docente.Perfil);
            cmd.Parameters.AddWithValue("@cat_minciencia", (object?)docente.CatMinciencia ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@conv_minciencia", docente.ConvMinciencia);
            cmd.Parameters.AddWithValue("@nacionalidad", docente.Nacionalidad);
            cmd.Parameters.AddWithValue("@linea_investigacion_principal", (object?)docente.LineaInvestigacionPrincipal ?? DBNull.Value);

            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> ActualizarParcialAsync(Docente docente, IReadOnlyCollection<string> campos)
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
                    case "nombres": sets.Add("nombres=@nombres"); cmd.Parameters.AddWithValue("@nombres", docente.Nombres); break;
                    case "apellidos": sets.Add("apellidos=@apellidos"); cmd.Parameters.AddWithValue("@apellidos", docente.Apellidos); break;
                    case "genero": sets.Add("genero=@genero"); cmd.Parameters.AddWithValue("@genero", docente.Genero); break;
                    case "cargo": sets.Add("cargo=@cargo"); cmd.Parameters.AddWithValue("@cargo", docente.Cargo); break;
                    case "fechanacimiento": sets.Add("fecha_nacimiento=@fecha_nacimiento"); cmd.Parameters.AddWithValue("@fecha_nacimiento", DateTime.Parse(docente.FechaNacimiento)); break;
                    case "correo": sets.Add("correo=@correo"); cmd.Parameters.AddWithValue("@correo", docente.Correo); break;
                    case "telefono": sets.Add("telefono=@telefono"); cmd.Parameters.AddWithValue("@telefono", docente.Telefono); break;
                    case "urlcvlac": sets.Add("url_cvlac=@url_cvlac"); cmd.Parameters.AddWithValue("@url_cvlac", docente.UrlCvlac); break;
                    case "fechaactualizacion": sets.Add("fecha_actualizacion=@fecha_actualizacion"); cmd.Parameters.AddWithValue("@fecha_actualizacion", DateTime.Parse(docente.FechaActualizacion)); break;
                    case "escalafon": sets.Add("escalafon=@escalafon"); cmd.Parameters.AddWithValue("@escalafon", docente.Escalafon); break;
                    case "perfil": sets.Add("perfil=@perfil"); cmd.Parameters.AddWithValue("@perfil", docente.Perfil); break;
                    case "catminciencia": sets.Add("cat_minciencia=@cat_minciencia"); cmd.Parameters.AddWithValue("@cat_minciencia", (object?)docente.CatMinciencia ?? DBNull.Value); break;
                    case "convminciencia": sets.Add("conv_minciencia=@conv_minciencia"); cmd.Parameters.AddWithValue("@conv_minciencia", docente.ConvMinciencia); break;
                    case "nacionalidad": sets.Add("nacionalidad=@nacionalidad"); cmd.Parameters.AddWithValue("@nacionalidad", docente.Nacionalidad); break;
                    case "lineainvestigacionprincipal": sets.Add("linea_investigacion_principal=@linea_investigacion_principal"); cmd.Parameters.AddWithValue("@linea_investigacion_principal", (object?)docente.LineaInvestigacionPrincipal ?? DBNull.Value); break;
                }
            }

            if (sets.Count == 0) return 0;
            cmd.CommandText = $"UPDATE docente SET {string.Join(", ", sets)} WHERE cedula=@cedula AND activo=1";
            cmd.Parameters.AddWithValue("@cedula", docente.Cedula);
            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> RetirarAsync(int cedula)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand("UPDATE docente SET activo = 0 WHERE cedula = @cedula AND activo = 1", conexion);
            cmd.Parameters.AddWithValue("@cedula", cedula);
            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<bool> TieneAsociadosActivosAsync(int cedula)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();

            var cmd = new SqlCommand(@"SELECT CASE WHEN EXISTS (SELECT 1 FROM estudios_realizados WHERE docente = @cedula AND activo = 1)
                                             OR EXISTS (SELECT 1 FROM evaluacion_docente WHERE docente = @cedula AND activo = 1)
                                             OR EXISTS (SELECT 1 FROM reconocimiento WHERE docente = @cedula AND activo = 1)
                                             OR EXISTS (SELECT 1 FROM experiecia WHERE docente = @cedula AND activo = 1)
                                             OR EXISTS (SELECT 1 FROM docente_departamento WHERE docente = @cedula AND activo = 1)
                                             OR EXISTS (SELECT 1 FROM intereses_futuros WHERE docente = @cedula AND activo = 1)
                                             OR EXISTS (SELECT 1 FROM red_docente WHERE docente = @cedula AND activo = 1)
                                        THEN 1 ELSE 0 END", conexion);
            cmd.Parameters.AddWithValue("@cedula", cedula);
            var result = (int)await cmd.ExecuteScalarAsync();
            return result == 1;
        }

        private Docente Mapear(SqlDataReader lector)
        {
            return new Docente
            {
                Cedula = lector.GetInt32(0),
                Nombres = lector.GetString(1),
                Apellidos = lector.GetString(2),
                Genero = lector.GetString(3),
                Cargo = lector.GetString(4),
                FechaNacimiento = lector.GetDateTime(5).ToString("yyyy-MM-dd"),
                Correo = lector.GetString(6),
                Telefono = lector.GetString(7),
                UrlCvlac = lector.GetString(8),
                FechaActualizacion = lector.GetDateTime(9).ToString("yyyy-MM-dd"),
                Escalafon = lector.GetString(10),
                Perfil = lector.GetString(11),
                CatMinciencia = lector.IsDBNull(12) ? null : lector.GetString(12),
                ConvMinciencia = lector.GetString(13),
                Nacionalidad = lector.GetString(14),
                LineaInvestigacionPrincipal = lector.IsDBNull(15) ? (int?)null : lector.GetInt32(15),
                TotalEstudios = lector.GetInt32(16),
                Activo = lector.GetBoolean(17)
            };
        }
    }
}
