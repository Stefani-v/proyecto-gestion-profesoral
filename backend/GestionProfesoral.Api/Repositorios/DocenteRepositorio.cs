using System.Data;
using Dapper;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios
{
    // Persistencia de `docente` exclusivamente a través de procedimientos
    // almacenados (CommandType.StoredProcedure). No hay SQL de negocio aquí.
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
            var grid = await conexion.QueryMultipleAsync(
                "sp_listar_docente",
                new { limite },
                commandType: CommandType.StoredProcedure);

            int total = await grid.ReadFirstOrDefaultAsync<int?>() ?? 0;
            var datos = await grid.ReadAsync<Docente>();
            return (total, datos.ToList());
        }

        public async Task<Docente?> ObtenerPorCedulaAsync(int cedula)
        {
            using var conexion = _fabrica.Crear();
            return await conexion.QueryFirstOrDefaultAsync<Docente>(
                "sp_consultar_docente",
                new { cedula },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<bool> ExisteActivoAsync(int cedula)
        {
            return await ObtenerPorCedulaAsync(cedula) is not null;
        }

        public async Task<bool> ExisteCedulaActivaORetiradaAsync(int cedula)
        {
            // El SP de consulta filtra activo = 1. Un duplicado retirado lo
            // detecta la base (PK) y el middleware lo traduce a 409.
            return await ObtenerPorCedulaAsync(cedula) is not null;
        }

        public async Task<int> CrearAsync(Docente docente)
        {
            using var conexion = _fabrica.Crear();
            var creado = await conexion.QueryFirstOrDefaultAsync<Docente>(
                "sp_crear_docente",
                Parametros(docente),
                commandType: CommandType.StoredProcedure);

            return creado is null ? 0 : 1;
        }

        public async Task<int> ReemplazarAsync(Docente docente)
        {
            using var conexion = _fabrica.Crear();
            var actualizado = await conexion.QueryFirstOrDefaultAsync<Docente>(
                "sp_actualizar_docente",
                Parametros(docente),
                commandType: CommandType.StoredProcedure);

            return actualizado is null ? 0 : 1;
        }

        public async Task<int> ActualizarParcialAsync(Docente docente, IReadOnlyCollection<string> campos)
        {
            // El servicio ya fusionó la fila existente con los cambios.
            if (campos.Count == 0) return 0;
            return await ReemplazarAsync(docente);
        }

        public async Task<int> RetirarAsync(int cedula)
        {
            using var conexion = _fabrica.Crear();
            return await conexion.ExecuteScalarAsync<int>(
                "sp_eliminar_docente",
                new { cedula },
                commandType: CommandType.StoredProcedure);
        }

        private static object Parametros(Docente docente)
        {
            return new
            {
                cedula = docente.Cedula,
                nombres = docente.Nombres,
                apellidos = docente.Apellidos,
                genero = docente.Genero,
                cargo = docente.Cargo,
                fecha_nacimiento = DateTime.Parse(docente.FechaNacimiento),
                correo = docente.Correo,
                telefono = docente.Telefono,
                url_cvlac = docente.UrlCvlac,
                fecha_actualizacion = DateTime.Parse(docente.FechaActualizacion),
                escalafon = docente.Escalafon,
                perfil = docente.Perfil,
                cat_minciencia = docente.CatMinciencia,
                conv_minciencia = docente.ConvMinciencia,
                nacionalidad = docente.Nacionalidad,
                linea_investigacion_principal = docente.LineaInvestigacionPrincipal is > 0
                    ? docente.LineaInvestigacionPrincipal
                    : null
            };
        }
    }
}
