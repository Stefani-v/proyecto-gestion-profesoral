using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Servicios
{
    public class InteresFuturoServicio : IServicioInteresFuturo
    {
        private readonly IRepositorioInteresFuturo _repositorio;

        public InteresFuturoServicio(IRepositorioInteresFuturo repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<object> ListarAsync(int? limite)
        {
            var lim = limite ?? 20;
            var (total, datos) = await _repositorio.ListarAsync(lim);
            return new { total, limite = lim, datos };
        }

        public async Task<InteresFuturo> CrearAsync(InteresFuturo interes)
        {
            if (string.IsNullOrWhiteSpace(interes.TerminoClave)) throw new ValidacionExcepcion("terminoClave es obligatorio.");
            if (await _repositorio.ExisteParejaActivaORetiradaAsync(interes.Docente, interes.TerminoClave))
            {
                throw new ConflictoExcepcion("Ya existe la asociación entre el docente y el término clave.");
            }
            try
            {
                await _repositorio.CrearAsync(interes);
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
            {
                throw new ConflictoExcepcion("El docente o el término clave no existe o está retirado.");
            }
            interes.Activo = true;
            return interes;
        }

        public async Task EliminarAsync(int docente, string terminoClave)
        {
            if (await _repositorio.ExisteParejaAsync(docente, terminoClave))
            {
                var filas = await _repositorio.RetirarAsync(docente, terminoClave);
                if (filas == 0) throw new NoEncontradoExcepcion("Interés futuro no encontrado.");
                return;
            }
            throw new NoEncontradoExcepcion("Interés futuro no encontrado.");
        }
    }
}
