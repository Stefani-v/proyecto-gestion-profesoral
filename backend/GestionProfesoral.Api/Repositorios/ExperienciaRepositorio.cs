using System.Data;
using Dapper;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios
{
    // Persistencia de `experiecia` solo con procedimientos almacenados.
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
            var grid = await conexion.QueryMultipleAsync(
                "sp_listar_experiecia",
                new { limite },
                commandType: CommandType.StoredProcedure);

            int total = await grid.ReadFirstOrDefaultAsync<int?>() ?? 0;
            var datos = await grid.ReadAsync<Experiencia>();
            return (total, datos.ToList());
        }

        public async Task<(int total, IEnumerable<Experiencia> datos)> ListarPorDocenteAsync(
            int docente, int limite)
        {
            using var conexion = _fabrica.Crear();
            var grid = await conexion.QueryMultipleAsync(
                "sp_listar_experiecia",
                new { limite, docente },
                commandType: CommandType.StoredProcedure);

            int total = await grid.ReadFirstOrDefaultAsync<int?>() ?? 0;
            var datos = await grid.ReadAsync<Experiencia>();
            return (total, datos.ToList());
        }

        public async Task<Experiencia?> ObtenerPorIdAsync(int id)
        {
            using var conexion = _fabrica.Crear();
            return await conexion.QueryFirstOrDefaultAsync<Experiencia>(
                "sp_consultar_experiecia",
                new { id },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> CrearAsync(Experiencia experiencia)
        {
            using var conexion = _fabrica.Crear();
            var creada = await conexion.QueryFirstOrDefaultAsync<Experiencia>(
                "sp_crear_experiecia",
                new
                {
                    nombre_cargo = experiencia.NombreCargo,
                    institucion = experiencia.Institucion,
                    tipo = experiencia.Tipo,
                    fecha_inicio = DateTime.Parse(experiencia.FechaInicio),
                    fecha_fin = string.IsNullOrWhiteSpace(experiencia.FechaFin)
                        ? (DateTime?)null
                        : DateTime.Parse(experiencia.FechaFin),
                    docente = experiencia.Docente
                },
                commandType: CommandType.StoredProcedure);

            return creada?.Id ?? 0;
        }

        public async Task<List<Experiencia>> CrearLoteAsync(
            int docente, IReadOnlyList<Experiencia> filas)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();
            using var transaccion = conexion.BeginTransaction();

            try
            {
                var creadas = new List<Experiencia>(filas.Count);

                foreach (Experiencia experiencia in filas)
                {
                    experiencia.Docente = docente;

                    var fila = await conexion.QueryFirstOrDefaultAsync<Experiencia>(
                        "sp_crear_experiecia",
                        new
                        {
                            nombre_cargo = experiencia.NombreCargo,
                            institucion = experiencia.Institucion,
                            tipo = experiencia.Tipo,
                            fecha_inicio = DateTime.Parse(experiencia.FechaInicio),
                            fecha_fin = string.IsNullOrWhiteSpace(experiencia.FechaFin)
                                ? (DateTime?)null
                                : DateTime.Parse(experiencia.FechaFin),
                            docente = experiencia.Docente
                        },
                        transaccion,
                        commandType: CommandType.StoredProcedure);

                    if (fila is not null)
                    {
                        creadas.Add(fila);
                    }
                }

                transaccion.Commit();
                return creadas;
            }
            catch
            {
                transaccion.Rollback();
                throw;
            }
        }

        public async Task<int> ReemplazarAsync(Experiencia experiencia)
        {
            using var conexion = _fabrica.Crear();
            var actualizada = await conexion.QueryFirstOrDefaultAsync<Experiencia>(
                "sp_actualizar_experiecia",
                new
                {
                    id = experiencia.Id,
                    nombre_cargo = experiencia.NombreCargo,
                    institucion = experiencia.Institucion,
                    tipo = experiencia.Tipo,
                    fecha_inicio = DateTime.Parse(experiencia.FechaInicio),
                    fecha_fin = string.IsNullOrWhiteSpace(experiencia.FechaFin)
                        ? (DateTime?)null
                        : DateTime.Parse(experiencia.FechaFin),
                    docente = experiencia.Docente
                },
                commandType: CommandType.StoredProcedure);

            return actualizada is null ? 0 : 1;
        }

        public async Task<int> ActualizarParcialAsync(Experiencia experiencia, IReadOnlyCollection<string> campos)
        {
            if (campos.Count == 0) return 0;
            return await ReemplazarAsync(experiencia);
        }

        public async Task<int> RetirarAsync(int id)
        {
            using var conexion = _fabrica.Crear();
            return await conexion.ExecuteScalarAsync<int>(
                "sp_eliminar_experiecia",
                new { id },
                commandType: CommandType.StoredProcedure);
        }
    }
}
