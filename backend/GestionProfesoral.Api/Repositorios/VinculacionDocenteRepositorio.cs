using System.Data;
using Dapper;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios
{
    // Persistencia de `docente_departamento` solo con procedimientos.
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
            var grid = await conexion.QueryMultipleAsync(
                "sp_listar_docente_departamento",
                new { limite },
                commandType: CommandType.StoredProcedure);

            int total = await grid.ReadFirstOrDefaultAsync<int?>() ?? 0;
            var datos = await grid.ReadAsync<VinculacionDocente>();
            return (total, datos.ToList());
        }

        public async Task<VinculacionDocente?> ObtenerAsync(int docente, int programa)
        {
            using var conexion = _fabrica.Crear();
            return await conexion.QueryFirstOrDefaultAsync<VinculacionDocente>(
                "sp_consultar_docente_departamento",
                new { docente, programa },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<bool> ExisteParejaAsync(int docente, int programa)
        {
            return await ObtenerAsync(docente, programa) is not null;
        }

        public async Task<bool> ExisteParejaActivaORetiradaAsync(int docente, int programa)
        {
            // El SP filtra activo = 1; la pareja retirada la detecta la PK y
            // el middleware la traduce a 409.
            return await ObtenerAsync(docente, programa) is not null;
        }

        public async Task<int> CrearAsync(VinculacionDocente vinculacion)
        {
            using var conexion = _fabrica.Crear();
            var creada = await conexion.QueryFirstOrDefaultAsync<VinculacionDocente>(
                "sp_crear_docente_departamento",
                Parametros(vinculacion),
                commandType: CommandType.StoredProcedure);

            return creada is null ? 0 : 1;
        }

        public async Task<int> ReemplazarAsync(VinculacionDocente vinculacion)
        {
            using var conexion = _fabrica.Crear();
            var actualizada = await conexion.QueryFirstOrDefaultAsync<VinculacionDocente>(
                "sp_actualizar_docente_departamento",
                Parametros(vinculacion),
                commandType: CommandType.StoredProcedure);

            return actualizada is null ? 0 : 1;
        }

        public async Task<int> ActualizarParcialAsync(VinculacionDocente vinculacion, IReadOnlyCollection<string> campos)
        {
            if (campos.Count == 0) return 0;
            return await ReemplazarAsync(vinculacion);
        }

        public async Task<int> RetirarAsync(int docente, int programa)
        {
            using var conexion = _fabrica.Crear();
            return await conexion.ExecuteScalarAsync<int>(
                "sp_eliminar_docente_departamento",
                new { docente, programa },
                commandType: CommandType.StoredProcedure);
        }

        private static object Parametros(VinculacionDocente vinculacion)
        {
            return new
            {
                docente = vinculacion.Docente,
                programa = vinculacion.Programa,
                dedicacion = vinculacion.Dedicacion,
                modalidad = vinculacion.Modalidad,
                fecha_ingreso = DateTime.Parse(vinculacion.FechaIngreso),
                fecha_salida = string.IsNullOrWhiteSpace(vinculacion.FechaSalida)
                    ? (DateTime?)null
                    : DateTime.Parse(vinculacion.FechaSalida)
            };
        }
    }
}
