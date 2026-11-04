using System.Data;
using Dapper;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios
{
    // Persistencia de `evaluacion_docente` solo con procedimientos.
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
            var grid = await conexion.QueryMultipleAsync(
                "sp_listar_evaluacion_docente",
                new { limite },
                commandType: CommandType.StoredProcedure);

            int total = await grid.ReadFirstOrDefaultAsync<int?>() ?? 0;
            var datos = await grid.ReadAsync<EvaluacionDocente>();
            return (total, datos.ToList());
        }

        public async Task<(int total, IEnumerable<EvaluacionDocente> datos)> ListarPorDocenteAsync(
            int docente, int limite)
        {
            using var conexion = _fabrica.Crear();
            var grid = await conexion.QueryMultipleAsync(
                "sp_listar_evaluacion_docente",
                new { limite, docente },
                commandType: CommandType.StoredProcedure);

            int total = await grid.ReadFirstOrDefaultAsync<int?>() ?? 0;
            var datos = await grid.ReadAsync<EvaluacionDocente>();
            return (total, datos.ToList());
        }

        public async Task<EvaluacionDocente?> ObtenerPorIdAsync(int id)
        {
            using var conexion = _fabrica.Crear();
            return await conexion.QueryFirstOrDefaultAsync<EvaluacionDocente>(
                "sp_consultar_evaluacion_docente",
                new { id },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> CrearAsync(EvaluacionDocente evaluacion)
        {
            using var conexion = _fabrica.Crear();
            var creada = await conexion.QueryFirstOrDefaultAsync<EvaluacionDocente>(
                "sp_crear_evaluacion_docente",
                new
                {
                    calificacion = evaluacion.Calificacion,
                    semestre = evaluacion.Semestre,
                    docente = evaluacion.Docente
                },
                commandType: CommandType.StoredProcedure);

            return creada?.Id ?? 0;
        }

        public async Task<List<EvaluacionDocente>> CrearLoteAsync(
            int docente, IReadOnlyList<EvaluacionDocente> filas)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();
            using var transaccion = conexion.BeginTransaction();

            try
            {
                var creadas = new List<EvaluacionDocente>(filas.Count);

                foreach (EvaluacionDocente evaluacion in filas)
                {
                    evaluacion.Docente = docente;

                    var fila = await conexion.QueryFirstOrDefaultAsync<EvaluacionDocente>(
                        "sp_crear_evaluacion_docente",
                        new
                        {
                            calificacion = evaluacion.Calificacion,
                            semestre = evaluacion.Semestre,
                            docente = evaluacion.Docente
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

        public async Task<int> ReemplazarAsync(EvaluacionDocente evaluacion)
        {
            using var conexion = _fabrica.Crear();
            var actualizada = await conexion.QueryFirstOrDefaultAsync<EvaluacionDocente>(
                "sp_actualizar_evaluacion_docente",
                Parametros(evaluacion, evaluacion.Id),
                commandType: CommandType.StoredProcedure);

            return actualizada is null ? 0 : 1;
        }

        public async Task<int> ActualizarParcialAsync(EvaluacionDocente evaluacion, IReadOnlyCollection<string> campos)
        {
            if (campos.Count == 0) return 0;
            return await ReemplazarAsync(evaluacion);
        }

        public async Task<int> RetirarAsync(int id)
        {
            using var conexion = _fabrica.Crear();
            return await conexion.ExecuteScalarAsync<int>(
                "sp_eliminar_evaluacion_docente",
                new { id },
                commandType: CommandType.StoredProcedure);
        }

        private static object Parametros(EvaluacionDocente evaluacion, int? id = null)
        {
            return new
            {
                id,
                calificacion = evaluacion.Calificacion,
                semestre = evaluacion.Semestre,
                docente = evaluacion.Docente
            };
        }
    }
}
