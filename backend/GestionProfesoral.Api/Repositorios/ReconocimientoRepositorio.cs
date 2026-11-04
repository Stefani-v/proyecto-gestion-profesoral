using System.Data;
using Dapper;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios
{
    // Persistencia de `reconocimiento` solo con procedimientos almacenados.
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
            var grid = await conexion.QueryMultipleAsync(
                "sp_listar_reconocimiento",
                new { limite },
                commandType: CommandType.StoredProcedure);

            int total = await grid.ReadFirstOrDefaultAsync<int?>() ?? 0;
            var datos = await grid.ReadAsync<Reconocimiento>();
            return (total, datos.ToList());
        }

        public async Task<(int total, IEnumerable<Reconocimiento> datos)> ListarPorDocenteAsync(
            int docente, int limite)
        {
            using var conexion = _fabrica.Crear();
            var grid = await conexion.QueryMultipleAsync(
                "sp_listar_reconocimiento",
                new { limite, docente },
                commandType: CommandType.StoredProcedure);

            int total = await grid.ReadFirstOrDefaultAsync<int?>() ?? 0;
            var datos = await grid.ReadAsync<Reconocimiento>();
            return (total, datos.ToList());
        }

        public async Task<Reconocimiento?> ObtenerPorIdAsync(int id)
        {
            using var conexion = _fabrica.Crear();
            return await conexion.QueryFirstOrDefaultAsync<Reconocimiento>(
                "sp_consultar_reconocimiento",
                new { id },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> CrearAsync(Reconocimiento reconocimiento)
        {
            using var conexion = _fabrica.Crear();
            var creado = await conexion.QueryFirstOrDefaultAsync<Reconocimiento>(
                "sp_crear_reconocimiento",
                new
                {
                    tipo = reconocimiento.Tipo,
                    fecha = DateTime.Parse(reconocimiento.Fecha),
                    institucion = reconocimiento.Institucion,
                    nombre = reconocimiento.Nombre,
                    ambito = reconocimiento.Ambito,
                    docente = reconocimiento.Docente
                },
                commandType: CommandType.StoredProcedure);

            return creado?.Id ?? 0;
        }

        public async Task<List<Reconocimiento>> CrearLoteAsync(
            int docente, IReadOnlyList<Reconocimiento> filas)
        {
            using var conexion = _fabrica.Crear();
            await conexion.OpenAsync();
            using var transaccion = conexion.BeginTransaction();

            try
            {
                var creados = new List<Reconocimiento>(filas.Count);

                foreach (Reconocimiento reconocimiento in filas)
                {
                    reconocimiento.Docente = docente;

                    var fila = await conexion.QueryFirstOrDefaultAsync<Reconocimiento>(
                        "sp_crear_reconocimiento",
                        new
                        {
                            tipo = reconocimiento.Tipo,
                            fecha = DateTime.Parse(reconocimiento.Fecha),
                            institucion = reconocimiento.Institucion,
                            nombre = reconocimiento.Nombre,
                            ambito = reconocimiento.Ambito,
                            docente = reconocimiento.Docente
                        },
                        transaccion,
                        commandType: CommandType.StoredProcedure);

                    if (fila is not null)
                    {
                        creados.Add(fila);
                    }
                }

                transaccion.Commit();
                return creados;
            }
            catch
            {
                transaccion.Rollback();
                throw;
            }
        }

        public async Task<int> ReemplazarAsync(Reconocimiento reconocimiento)
        {
            using var conexion = _fabrica.Crear();
            var actualizado = await conexion.QueryFirstOrDefaultAsync<Reconocimiento>(
                "sp_actualizar_reconocimiento",
                new
                {
                    id = reconocimiento.Id,
                    tipo = reconocimiento.Tipo,
                    fecha = DateTime.Parse(reconocimiento.Fecha),
                    institucion = reconocimiento.Institucion,
                    nombre = reconocimiento.Nombre,
                    ambito = reconocimiento.Ambito,
                    docente = reconocimiento.Docente
                },
                commandType: CommandType.StoredProcedure);

            return actualizado is null ? 0 : 1;
        }

        public async Task<int> ActualizarParcialAsync(Reconocimiento reconocimiento, IReadOnlyCollection<string> campos)
        {
            if (campos.Count == 0) return 0;
            return await ReemplazarAsync(reconocimiento);
        }

        public async Task<int> RetirarAsync(int id)
        {
            using var conexion = _fabrica.Crear();
            return await conexion.ExecuteScalarAsync<int>(
                "sp_eliminar_reconocimiento",
                new { id },
                commandType: CommandType.StoredProcedure);
        }
    }
}
