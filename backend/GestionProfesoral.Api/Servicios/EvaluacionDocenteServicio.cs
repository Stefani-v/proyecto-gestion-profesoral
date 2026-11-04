using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Servicios
{
    public class EvaluacionDocenteServicio : IServicioEvaluacionDocente
    {
        private readonly IRepositorioEvaluacionDocente _repositorio;
        private readonly IRepositorioDocente _docentes;

        public EvaluacionDocenteServicio(
            IRepositorioEvaluacionDocente repositorio,
            IRepositorioDocente docentes)
        {
            _repositorio = repositorio;
            _docentes = docentes;
        }

        public async Task<PagedResult<EvaluacionDocente>> ListarAsync(string? limite)
        {
            int lim = AyudasValidacion.Limite(limite);
            var (total, datos) = await _repositorio.ListarAsync(lim);
            return new PagedResult<EvaluacionDocente>
            {
                Total = total,
                Limite = lim,
                Datos = datos.ToList()
            };
        }

        public async Task<PagedResult<EvaluacionDocente>> ListarPorDocenteAsync(
            int cedula, string? limite)
        {
            int lim = AyudasValidacion.Limite(limite);

            if (!await _docentes.ExisteActivoAsync(cedula))
            {
                throw new NoEncontradoExcepcion("Docente no encontrado.");
            }

            var (total, datos) = await _repositorio.ListarPorDocenteAsync(cedula, lim);
            return new PagedResult<EvaluacionDocente>
            {
                Total = total,
                Limite = lim,
                Datos = datos.ToList()
            };
        }

        public async Task<List<EvaluacionDocente>> CrearLoteAsync(
            int cedula, CrearEvaluacionesDocenteLotePeticion peticion)
        {
            var detalles = new List<DetalleValidacion>();

            if (peticion.Filas is null || peticion.Filas.Count == 0)
            {
                detalles.Add(new DetalleValidacion("filas",
                    "El campo filas debe traer al menos una evaluación."));
                AyudasValidacion.LanzarSiHayDetalles(detalles);
            }

            var filas = peticion.Filas!;
            var evaluaciones = new List<EvaluacionDocente>(filas.Count);

            for (int i = 0; i < filas.Count; i++)
            {
                string prefijo = $"filas[{i}].";
                CrearEvaluacionDocenteFilaPeticion fila = filas[i];

                if (fila.Calificacion is null)
                {
                    detalles.Add(new DetalleValidacion(prefijo + "calificacion",
                        "El campo calificacion es obligatorio."));
                }
                else if (fila.Calificacion < 0)
                {
                    detalles.Add(new DetalleValidacion(prefijo + "calificacion",
                        "La calificación debe ser mayor o igual a 0."));
                }

                AyudasValidacion.ObligatorioTexto(detalles, prefijo + "semestre", fila.Semestre);

                evaluaciones.Add(new EvaluacionDocente
                {
                    Calificacion = fila.Calificacion ?? 0,
                    Semestre = fila.Semestre ?? string.Empty,
                    Docente = cedula
                });
            }

            AyudasValidacion.LanzarSiHayDetalles(detalles);

            try
            {
                return await _repositorio.CrearLoteAsync(cedula, evaluaciones);
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
            {
                throw new ConflictoExcepcion("El docente no existe o está retirado.");
            }
        }

        public async Task<EvaluacionDocente> ObtenerPorIdAsync(int id)
        {
            var e = await _repositorio.ObtenerPorIdAsync(id);
            if (e == null) throw new NoEncontradoExcepcion("Evaluación docente no encontrada.");
            return e;
        }

        public async Task<EvaluacionDocente> CrearAsync(EvaluacionDocente evaluacion)
        {
            Validar(evaluacion);
            try
            {
                var id = await _repositorio.CrearAsync(evaluacion);
                return await _repositorio.ObtenerPorIdAsync(id) ?? new EvaluacionDocente { Id = id, Calificacion = evaluacion.Calificacion, Semestre = evaluacion.Semestre, Docente = evaluacion.Docente, Activo = true };
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
            {
                throw new ConflictoExcepcion("El docente no existe o está retirado.");
            }
        }

        public async Task<EvaluacionDocente> ReemplazarAsync(int id, EvaluacionDocente evaluacion)
        {
            evaluacion.Id = id;
            Validar(evaluacion);
            var existente = await _repositorio.ObtenerPorIdAsync(id);
            if (existente == null) throw new NoEncontradoExcepcion("Evaluación docente no encontrada.");
            try
            {
                await _repositorio.ReemplazarAsync(evaluacion);
                return await _repositorio.ObtenerPorIdAsync(id) ?? evaluacion;
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
            {
                throw new ConflictoExcepcion("El docente no existe o está retirado.");
            }
        }

        public async Task<EvaluacionDocente> ActualizarParcialAsync(int id, Dictionary<string, object?> campos)
        {
            if (campos == null || campos.Count == 0) throw new ValidacionExcepcion("El cuerpo de la petición no puede estar vacío.");
            var existente = await _repositorio.ObtenerPorIdAsync(id);
            if (existente == null) throw new NoEncontradoExcepcion("Evaluación docente no encontrada.");

            var evaluacion = existente;
            var camposActualizar = new List<string>();

            foreach (var kv in campos)
            {
                var key = kv.Key.Replace("_", "").ToLower();
                switch (key)
                {
                    case "calificacion": 
                        if (double.TryParse(kv.Value?.ToString(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var cal)) { evaluacion.Calificacion = cal; }
                        else if (double.TryParse(kv.Value?.ToString(), out cal)) { evaluacion.Calificacion = cal; }
                        else { throw new ValidacionExcepcion("calificacion debe ser numérica."); }
                        camposActualizar.Add("calificacion"); 
                        break;
                    case "semestre": evaluacion.Semestre = kv.Value?.ToString() ?? ""; camposActualizar.Add("semestre"); break;
                    case "docente": if (int.TryParse(kv.Value?.ToString(), out var d)) { evaluacion.Docente = d; camposActualizar.Add("docente"); } else throw new ValidacionExcepcion("docente debe ser entero."); break;
                }
            }

            try
            {
                if (camposActualizar.Count == 0)
            {
                throw new ValidacionExcepcion("No se enviaron campos editables.");
            }

            await _repositorio.ActualizarParcialAsync(evaluacion, camposActualizar);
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
            if (existente == null) throw new NoEncontradoExcepcion("Evaluación docente no encontrada.");
            var filas = await _repositorio.RetirarAsync(id);
            if (filas == 0) throw new NoEncontradoExcepcion("Evaluación docente no encontrada.");
        }

        private void Validar(EvaluacionDocente e)
        {
            if (string.IsNullOrWhiteSpace(e.Semestre)) throw new ValidacionExcepcion("semestre es obligatorio.");
            if (e.Calificacion < 0) throw new ValidacionExcepcion("calificacion debe ser mayor o igual a 0.");
        }
    }
}
