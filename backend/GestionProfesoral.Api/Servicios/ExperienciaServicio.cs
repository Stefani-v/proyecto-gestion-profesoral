using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Servicios
{
    public class ExperienciaServicio : IServicioExperiencia
    {
        private readonly IRepositorioExperiencia _repositorio;

        public ExperienciaServicio(IRepositorioExperiencia repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<object> ListarAsync(int? limite)
        {
            var lim = limite ?? 20;
            var (total, datos) = await _repositorio.ListarAsync(lim);
            return new { total, limite = lim, datos };
        }

        public async Task<Experiencia> ObtenerPorIdAsync(int id)
        {
            var e = await _repositorio.ObtenerPorIdAsync(id);
            if (e == null) throw new NoEncontradoExcepcion("Experiencia no encontrada.");
            return e;
        }

        public async Task<Experiencia> CrearAsync(Experiencia experiencia)
        {
            Validar(experiencia);
            try
            {
                var id = await _repositorio.CrearAsync(experiencia);
                return await _repositorio.ObtenerPorIdAsync(id) ?? new Experiencia { Id = id, NombreCargo = experiencia.NombreCargo, Institucion = experiencia.Institucion, Tipo = experiencia.Tipo, FechaInicio = experiencia.FechaInicio, FechaFin = experiencia.FechaFin, Docente = experiencia.Docente, Activo = true };
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
            {
                throw new ConflictoExcepcion("El docente no existe o está retirado.");
            }
        }

        public async Task<Experiencia> ReemplazarAsync(int id, Experiencia experiencia)
        {
            experiencia.Id = id;
            Validar(experiencia);
            var existente = await _repositorio.ObtenerPorIdAsync(id);
            if (existente == null) throw new NoEncontradoExcepcion("Experiencia no encontrada.");
            try
            {
                await _repositorio.ReemplazarAsync(experiencia);
                return await _repositorio.ObtenerPorIdAsync(id) ?? experiencia;
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
            {
                throw new ConflictoExcepcion("El docente no existe o está retirado.");
            }
        }

        public async Task<Experiencia> ActualizarParcialAsync(int id, Dictionary<string, object?> campos)
        {
            if (campos == null || campos.Count == 0) throw new ValidacionExcepcion("El cuerpo de la petición no puede estar vacío.");
            var existente = await _repositorio.ObtenerPorIdAsync(id);
            if (existente == null) throw new NoEncontradoExcepcion("Experiencia no encontrada.");

            var experiencia = new Experiencia { Id = id };
            var camposActualizar = new List<string>();

            foreach (var kv in campos)
            {
                var key = kv.Key.Replace("_", "").ToLower();
                switch (key)
                {
                    case "nombrecargo": experiencia.NombreCargo = kv.Value?.ToString() ?? ""; camposActualizar.Add("nombrecargo"); break;
                    case "institucion": experiencia.Institucion = kv.Value?.ToString() ?? ""; camposActualizar.Add("institucion"); break;
                    case "tipo": experiencia.Tipo = kv.Value?.ToString() ?? ""; camposActualizar.Add("tipo"); break;
                    case "fechainicio": experiencia.FechaInicio = kv.Value?.ToString() ?? ""; camposActualizar.Add("fechainicio"); break;
                    case "fechafin": experiencia.FechaFin = kv.Value?.ToString(); camposActualizar.Add("fechafin"); break;
                    case "docente": if (int.TryParse(kv.Value?.ToString(), out var d)) { experiencia.Docente = d; camposActualizar.Add("docente"); } else throw new ValidacionExcepcion("docente debe ser entero."); break;
                }
            }

            try
            {
                await _repositorio.ActualizarParcialAsync(experiencia, camposActualizar);
                return await _repositorio.ObtenerPorIdAsync(id) ?? existente;
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
            {
                throw new ConflictoExcepcion("El docente no existe o está retirado.");
            }
        }

        public async Task EliminarAsync(int id)
        {
            var existente = await _repositorio.ObtenerPorIdAsync(id);
            if (existente == null) throw new NoEncontradoExcepcion("Experiencia no encontrada.");
            var filas = await _repositorio.RetirarAsync(id);
            if (filas == 0) throw new NoEncontradoExcepcion("Experiencia no encontrada.");
        }

        private void Validar(Experiencia e)
        {
            if (string.IsNullOrWhiteSpace(e.NombreCargo)) throw new ValidacionExcepcion("nombreCargo es obligatorio.");
            if (string.IsNullOrWhiteSpace(e.Institucion)) throw new ValidacionExcepcion("institucion es obligatorio.");
            if (string.IsNullOrWhiteSpace(e.Tipo)) throw new ValidacionExcepcion("tipo es obligatorio.");
            if (string.IsNullOrWhiteSpace(e.FechaInicio)) throw new ValidacionExcepcion("fechaInicio es obligatorio.");
            if (!DateTime.TryParse(e.FechaInicio, out var fi) || fi.ToString("yyyy-MM-dd") != e.FechaInicio) throw new ValidacionExcepcion("fechaInicio debe tener formato YYYY-MM-DD.");
            if (!string.IsNullOrEmpty(e.FechaFin))
            {
                if (!DateTime.TryParse(e.FechaFin, out var ff) || ff.ToString("yyyy-MM-dd") != e.FechaFin) throw new ValidacionExcepcion("fechaFin debe tener formato YYYY-MM-DD.");
                if (ff < fi) throw new ValidacionExcepcion("fechaFin debe ser mayor o igual a fechaInicio.");
            }
        }
    }
}
