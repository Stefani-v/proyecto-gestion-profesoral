using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Servicios
{
    public class VinculacionDocenteServicio : IServicioVinculacionDocente
    {
        private readonly IRepositorioVinculacionDocente _repositorio;

        public VinculacionDocenteServicio(IRepositorioVinculacionDocente repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<PagedResult<VinculacionDocente>> ListarAsync(string? limite)
        {
            int lim = AyudasValidacion.Limite(limite);
            var (total, datos) = await _repositorio.ListarAsync(lim);
            return new PagedResult<VinculacionDocente>
            {
                Total = total,
                Limite = lim,
                Datos = datos.ToList()
            };
        }

        public async Task<VinculacionDocente> ObtenerAsync(int docente, int programa)
        {
            var v = await _repositorio.ObtenerAsync(docente, programa);
            if (v == null) throw new NoEncontradoExcepcion("Vinculación no encontrada.");
            return v;
        }

        public async Task<VinculacionDocente> CrearAsync(VinculacionDocente vinculacion)
        {
            Validar(vinculacion, true);
            if (await _repositorio.ExisteParejaActivaORetiradaAsync(vinculacion.Docente, vinculacion.Programa))
            {
                throw new ConflictoExcepcion("Ya existe la vinculación entre el docente y el programa.");
            }
            try
            {
                await _repositorio.CrearAsync(vinculacion);
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
            {
                throw new ConflictoExcepcion("El docente o el programa no existe o está retirado.");
            }
            return await _repositorio.ObtenerAsync(vinculacion.Docente, vinculacion.Programa) ?? vinculacion;
        }

        public async Task<VinculacionDocente> ReemplazarAsync(int docente, int programa, VinculacionDocente vinculacion)
        {
            if (docente != vinculacion.Docente || programa != vinculacion.Programa) throw new ValidacionExcepcion("Las claves de la URL no coinciden con las del cuerpo.");
            Validar(vinculacion, true);
            var existente = await _repositorio.ObtenerAsync(docente, programa);
            if (existente == null) throw new NoEncontradoExcepcion("Vinculación no encontrada.");
            await _repositorio.ReemplazarAsync(vinculacion);
            return await _repositorio.ObtenerAsync(docente, programa) ?? vinculacion;
        }

        public async Task<VinculacionDocente> ActualizarParcialAsync(int docente, int programa, Dictionary<string, object?> campos)
        {
            if (campos == null || campos.Count == 0) throw new ValidacionExcepcion("El cuerpo de la petición no puede estar vacío.");
            var existente = await _repositorio.ObtenerAsync(docente, programa);
            if (existente == null) throw new NoEncontradoExcepcion("Vinculación no encontrada.");

            var vinculacion = existente;
            var camposActualizar = new List<string>();

            foreach (var kv in campos)
            {
                var key = kv.Key.Replace("_", "").ToLower();
                switch (key)
                {
                    case "dedicacion": vinculacion.Dedicacion = kv.Value?.ToString() ?? ""; camposActualizar.Add("dedicacion"); break;
                    case "modalidad": vinculacion.Modalidad = kv.Value?.ToString() ?? ""; camposActualizar.Add("modalidad"); break;
                    case "fechaingreso": vinculacion.FechaIngreso = kv.Value?.ToString() ?? ""; camposActualizar.Add("fechaingreso"); break;
                    case "fechasalida": vinculacion.FechaSalida = kv.Value?.ToString(); camposActualizar.Add("fechasalida"); break;
                }
            }

            if (camposActualizar.Count == 0)
            {
                throw new ValidacionExcepcion("No se enviaron campos editables.");
            }

            await _repositorio.ActualizarParcialAsync(vinculacion, camposActualizar);
            return await _repositorio.ObtenerAsync(docente, programa) ?? existente;
        }

        public async Task EliminarAsync(int docente, int programa)
        {
            var existente = await _repositorio.ObtenerAsync(docente, programa);
            if (existente == null) throw new NoEncontradoExcepcion("Vinculación no encontrada.");
            var filas = await _repositorio.RetirarAsync(docente, programa);
            if (filas == 0) throw new NoEncontradoExcepcion("Vinculación no encontrada.");
        }

        private void Validar(VinculacionDocente v, bool completo)
        {
            if (string.IsNullOrWhiteSpace(v.Dedicacion)) throw new ValidacionExcepcion("dedicacion es obligatorio.");
            if (string.IsNullOrWhiteSpace(v.Modalidad)) throw new ValidacionExcepcion("modalidad es obligatorio.");
            if (string.IsNullOrWhiteSpace(v.FechaIngreso)) throw new ValidacionExcepcion("fechaIngreso es obligatorio.");

            if (!DateTime.TryParse(v.FechaIngreso, out var fi) || fi.ToString("yyyy-MM-dd") != v.FechaIngreso) throw new ValidacionExcepcion("fechaIngreso debe tener formato YYYY-MM-DD.");
            if (!string.IsNullOrEmpty(v.FechaSalida))
            {
                if (!DateTime.TryParse(v.FechaSalida, out var fs) || fs.ToString("yyyy-MM-dd") != v.FechaSalida) throw new ValidacionExcepcion("fechaSalida debe tener formato YYYY-MM-DD.");
                if (fs < fi) throw new ValidacionExcepcion("fechaSalida debe ser mayor o igual a fechaIngreso.");
            }
        }
    }
}
