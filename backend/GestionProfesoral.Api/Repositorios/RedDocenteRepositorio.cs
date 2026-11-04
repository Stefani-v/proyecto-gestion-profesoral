using System.Data;
using Dapper;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios
{
    // Persistencia de `red_docente` solo con procedimientos almacenados.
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
            var grid = await conexion.QueryMultipleAsync(
                "sp_listar_red_docente",
                new { limite },
                commandType: CommandType.StoredProcedure);

            int total = await grid.ReadFirstOrDefaultAsync<int?>() ?? 0;
            var datos = await grid.ReadAsync<RedDocente>();
            return (total, datos.ToList());
        }

        public async Task<RedDocente?> ObtenerAsync(int red, int docente)
        {
            using var conexion = _fabrica.Crear();
            return await conexion.QueryFirstOrDefaultAsync<RedDocente>(
                "sp_consultar_red_docente",
                new { red, docente },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<bool> ExisteParejaActivaORetiradaAsync(int red, int docente)
        {
            // El SP filtra activo = 1; la pareja retirada la detecta la PK y
            // el middleware la traduce a 409.
            return await ObtenerAsync(red, docente) is not null;
        }

        public async Task<int> CrearAsync(RedDocente redDocente)
        {
            using var conexion = _fabrica.Crear();
            var creada = await conexion.QueryFirstOrDefaultAsync<RedDocente>(
                "sp_crear_red_docente",
                Parametros(redDocente),
                commandType: CommandType.StoredProcedure);

            return creada is null ? 0 : 1;
        }

        public async Task<int> ReemplazarAsync(RedDocente redDocente)
        {
            using var conexion = _fabrica.Crear();
            var actualizada = await conexion.QueryFirstOrDefaultAsync<RedDocente>(
                "sp_actualizar_red_docente",
                Parametros(redDocente),
                commandType: CommandType.StoredProcedure);

            return actualizada is null ? 0 : 1;
        }

        public async Task<int> ActualizarParcialAsync(RedDocente redDocente, IReadOnlyCollection<string> campos)
        {
            if (campos.Count == 0) return 0;
            return await ReemplazarAsync(redDocente);
        }

        public async Task<int> RetirarAsync(int red, int docente)
        {
            using var conexion = _fabrica.Crear();
            return await conexion.ExecuteScalarAsync<int>(
                "sp_eliminar_red_docente",
                new { red, docente },
                commandType: CommandType.StoredProcedure);
        }

        private static object Parametros(RedDocente redDocente)
        {
            return new
            {
                red = redDocente.Red,
                docente = redDocente.Docente,
                fecha_inicio = DateTime.Parse(redDocente.FechaInicio),
                fecha_fin = string.IsNullOrWhiteSpace(redDocente.FechaFin)
                    ? (DateTime?)null
                    : DateTime.Parse(redDocente.FechaFin),
                act_destacadas = redDocente.ActDestacadas
            };
        }
    }
}
