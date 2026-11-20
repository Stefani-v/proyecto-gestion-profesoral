using System.Data;
using Dapper;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios
{
    // Persistencia de `intereses_futuros` solo con procedimientos almacenados.
    public class InteresFuturoRepositorio : IRepositorioInteresFuturo
    {
        private readonly SqlConnectionFactory _fabrica;

        public InteresFuturoRepositorio(SqlConnectionFactory fabrica)
        {
            _fabrica = fabrica;
        }

        public async Task<(int total, IEnumerable<InteresFuturo> datos)> ListarAsync(int limite)
        {
            using var conexion = _fabrica.Crear();
            var grid = await conexion.QueryMultipleAsync(
                "sp_listar_intereses_futuros",
                new { limite },
                commandType: CommandType.StoredProcedure);

            int total = await grid.ReadFirstOrDefaultAsync<int?>() ?? 0;
            var datos = await grid.ReadAsync<InteresFuturo>();
            return (total, datos.ToList());
        }

        public async Task<InteresFuturo?> ConsultarAsync(int docente, string terminoClave)
        {
            return await ObtenerAsync(docente, terminoClave);
        }

        public async Task<bool> ExisteParejaAsync(int docente, string terminoClave)
        {
            return await ObtenerAsync(docente, terminoClave) is not null;
        }

        public async Task<bool> ExisteParejaActivaORetiradaAsync(int docente, string terminoClave)
        {
            // El SP filtra activo = 1; una pareja retirada la detecta la PK y
            // el middleware la convierte en 409.
            return await ObtenerAsync(docente, terminoClave) is not null;
        }

        public async Task<int> CrearAsync(InteresFuturo interes)
        {
            using var conexion = _fabrica.Crear();
            var creado = await conexion.QueryFirstOrDefaultAsync<InteresFuturo>(
                "sp_crear_intereses_futuros",
                new { docente = interes.Docente, termino_clave = interes.TerminoClave },
                commandType: CommandType.StoredProcedure);

            return creado is null ? 0 : 1;
        }

        public async Task<int> RetirarAsync(int docente, string terminoClave)
        {
            using var conexion = _fabrica.Crear();
            return await conexion.ExecuteScalarAsync<int>(
                "sp_eliminar_intereses_futuros",
                new { docente, termino_clave = terminoClave },
                commandType: CommandType.StoredProcedure);
        }

        private async Task<InteresFuturo?> ObtenerAsync(int docente, string terminoClave)
        {
            using var conexion = _fabrica.Crear();
            return await conexion.QueryFirstOrDefaultAsync<InteresFuturo>(
                "sp_consultar_intereses_futuros",
                new { docente, termino_clave = terminoClave },
                commandType: CommandType.StoredProcedure);
        }
    }
}
