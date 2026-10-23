using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Servicios
{
    public interface IServicioDocente
    {
        Task<IEnumerable<Docente>> ListarAsync();
        Task<Docente> ObtenerPorIdAsync(int id);
        Task<Docente> CrearAsync(Docente docente);
    }

    public class DocenteServicio : IServicioDocente
    {
        private readonly IRepositorioDocente _repositorio;

        public DocenteServicio(IRepositorioDocente repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<IEnumerable<Docente>> ListarAsync() => await _repositorio.ListarAsync();

        public async Task<Docente> ObtenerPorIdAsync(int id)
        {
            var docente = await _repositorio.ObtenerPorIdAsync(id);
            if (docente == null) throw new NoEncontradoExcepcion("Docente no encontrado.");
            return docente;
        }

        public async Task<Docente> CrearAsync(Docente docente)
        {
            // Regla de negocio: Validar duplicidad de cédula (Lanza Error 409 en castellano)
            if (await _repositorio.ExisteCedulaAsync(docente.Cedula))
            {
                throw new ConflictoExcepcion("Ya existe un docente registrado con el número de cédula proporcionado.");
            }

            int id = await _repositorio.CrearAsync(docente);
            docente.Id = id;
            return docente;
        }
    }
}
