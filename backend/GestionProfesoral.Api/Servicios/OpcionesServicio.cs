using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Servicios
{
    // Opciones para los desplegables del frontend. Reutiliza los SP de listado
    // existentes con un límite máximo: no agrega procedimientos (se mantienen
    // exactamente los 80 del alcance v2).
    public class OpcionesServicio : IOpcionesServicio
    {
        private readonly IRepositorioDocente _docentes;
        private readonly IRepositorioPrograma _programas;
        private readonly IRepositorioArea _areas;
        private readonly IRepositorioTermino _terminos;
        private readonly IRepositorioRed _redes;
        private readonly IRepositorioLinea _lineas;
        private readonly IEstudioRealizadoRepositorio _estudios;

        public OpcionesServicio(
            IRepositorioDocente docentes,
            IRepositorioPrograma programas,
            IRepositorioArea areas,
            IRepositorioTermino terminos,
            IRepositorioRed redes,
            IRepositorioLinea lineas,
            IEstudioRealizadoRepositorio estudios)
        {
            _docentes = docentes;
            _programas = programas;
            _areas = areas;
            _terminos = terminos;
            _redes = redes;
            _lineas = lineas;
            _estudios = estudios;
        }

        public async Task<List<Opcion>?> ObtenerAsync(string recurso)
        {
            return recurso.Trim().ToLowerInvariant() switch
            {
                "docentes" => (await _docentes.ListarAsync(int.MaxValue)).datos
                    .Select(d => new Opcion
                    {
                        Clave = d.Cedula.ToString(),
                        Etiqueta = $"{d.Nombres} {d.Apellidos}"
                    }).ToList(),

                "programas" => (await _programas.ObtenerTodosAsync(int.MaxValue))
                    .Select(p => new Opcion
                    {
                        Clave = p.Id.ToString(),
                        Etiqueta = p.Nombre
                    }).ToList(),

                "areas" => (await _areas.ObtenerTodosAsync(int.MaxValue))
                    .Select(a => new Opcion
                    {
                        Clave = a.Id,
                        Etiqueta = $"{a.GranArea} · {a.Area} · {a.Disciplina}"
                    }).ToList(),

                "terminos-clave" => (await _terminos.ObtenerTodosAsync(int.MaxValue))
                    .Select(t => new Opcion
                    {
                        Clave = t.Termino,
                        Etiqueta = t.Termino
                    }).ToList(),

                "redes" => (await _redes.ObtenerTodosAsync(int.MaxValue))
                    .Select(r => new Opcion
                    {
                        Clave = r.Idr.ToString(),
                        Etiqueta = r.Nombre
                    }).ToList(),

                "lineas-investigacion" => (await _lineas.ObtenerTodosAsync(int.MaxValue))
                    .Select(l => new Opcion
                    {
                        Clave = l.Id.ToString(),
                        Etiqueta = l.Nombre
                    }).ToList(),

                "estudios-realizados" => (await _estudios.ObtenerTodosAsync(int.MaxValue))
                    .Select(e => new Opcion
                    {
                        Clave = e.Id.ToString(),
                        Etiqueta = $"{e.Titulo} - {e.Universidad}"
                    }).ToList(),

                _ => null
            };
        }
    }
}
