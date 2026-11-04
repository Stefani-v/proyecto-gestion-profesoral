using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Servicios
{
    public class RedDocenteServicio : IServicioRedDocente
    {
        private readonly IRepositorioRedDocente _repositorio;

        public RedDocenteServicio(IRepositorioRedDocente repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<PagedResult<RedDocente>> ListarAsync(string? limite)
        {
            int lim = AyudasValidacion.Limite(limite);
            var (total, datos) = await _repositorio.ListarAsync(lim);
            return new PagedResult<RedDocente>
            {
                Total = total,
                Limite = lim,
                Datos = datos.ToList()
            };
        }

        public async Task<RedDocente> ObtenerAsync(int red, int docente)
        {
            var r = await _repositorio.ObtenerAsync(red, docente);
            if (r == null) throw new NoEncontradoExcepcion("Red docente no encontrada.");
            return r;
        }

        public async Task<RedDocente> CrearAsync(RedDocente redDocente)
        {
            Validar(redDocente);
            if (await _repositorio.ExisteParejaActivaORetiradaAsync(redDocente.Red, redDocente.Docente))
            {
                throw new ConflictoExcepcion("Ya existe la relación entre la red y el docente.");
            }
            try
            {
                await _repositorio.CrearAsync(redDocente);
                return await _repositorio.ObtenerAsync(redDocente.Red, redDocente.Docente) ?? redDocente;
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
            {
                throw new ConflictoExcepcion("La red o el docente no existe o está retirado.");
            }
        }

        public async Task<RedDocente> ReemplazarAsync(int red, int docente, RedDocente redDocente)
        {
            if (red != redDocente.Red || docente != redDocente.Docente) throw new ValidacionExcepcion("Las claves de la URL no coinciden con las del cuerpo.");
            Validar(redDocente);
            var existente = await _repositorio.ObtenerAsync(red, docente);
            if (existente == null) throw new NoEncontradoExcepcion("Red docente no encontrada.");
            try
            {
                await _repositorio.ReemplazarAsync(redDocente);
                return await _repositorio.ObtenerAsync(red, docente) ?? redDocente;
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
            {
                throw new ConflictoExcepcion("La red o el docente no existe o está retirado.");
            }
        }

        public async Task<RedDocente> ActualizarParcialAsync(int red, int docente, Dictionary<string, object?> campos)
        {
            if (campos == null || campos.Count == 0) throw new ValidacionExcepcion("El cuerpo de la petición no puede estar vacío.");
            var existente = await _repositorio.ObtenerAsync(red, docente);
            if (existente == null) throw new NoEncontradoExcepcion("Red docente no encontrada.");

            var redDocente = existente;
            var camposActualizar = new List<string>();

            foreach (var kv in campos)
            {
                var key = kv.Key.Replace("_", "").ToLower();
                switch (key)
                {
                    case "fechainicio": redDocente.FechaInicio = kv.Value?.ToString() ?? ""; camposActualizar.Add("fechainicio"); break;
                    case "fechafin": redDocente.FechaFin = kv.Value?.ToString(); camposActualizar.Add("fechafin"); break;
                    case "actdestacadas": redDocente.ActDestacadas = kv.Value?.ToString() ?? ""; camposActualizar.Add("actdestacadas"); break;
                }
            }

            try
            {
                if (camposActualizar.Count == 0)
            {
                throw new ValidacionExcepcion("No se enviaron campos editables.");
            }

            await _repositorio.ActualizarParcialAsync(redDocente, camposActualizar);
                return await _repositorio.ObtenerAsync(red, docente) ?? existente;
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
            {
                throw new ConflictoExcepcion("La red o el docente no existe o está retirado.");
            }
        }

        public async Task EliminarAsync(int red, int docente)
        {
            var existente = await _repositorio.ObtenerAsync(red, docente);
            if (existente == null) throw new NoEncontradoExcepcion("Red docente no encontrada.");
            var filas = await _repositorio.RetirarAsync(red, docente);
            if (filas == 0) throw new NoEncontradoExcepcion("Red docente no encontrada.");
        }

        private void Validar(RedDocente r)
        {
            if (string.IsNullOrWhiteSpace(r.FechaInicio)) throw new ValidacionExcepcion("fechaInicio es obligatorio.");
            if (string.IsNullOrWhiteSpace(r.ActDestacadas)) throw new ValidacionExcepcion("actDestacadas es obligatorio.");
            if (!DateTime.TryParse(r.FechaInicio, out var fi) || fi.ToString("yyyy-MM-dd") != r.FechaInicio) throw new ValidacionExcepcion("fechaInicio debe tener formato YYYY-MM-DD.");
            if (!string.IsNullOrEmpty(r.FechaFin))
            {
                if (!DateTime.TryParse(r.FechaFin, out var ff) || ff.ToString("yyyy-MM-dd") != r.FechaFin) throw new ValidacionExcepcion("fechaFin debe tener formato YYYY-MM-DD.");
                if (ff < fi) throw new ValidacionExcepcion("fechaFin debe ser mayor o igual a fechaInicio.");
            }
        }
    }
}
