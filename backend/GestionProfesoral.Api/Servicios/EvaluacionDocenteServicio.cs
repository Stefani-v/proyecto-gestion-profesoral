using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Servicios
{
    public class EvaluacionDocenteServicio : IServicioEvaluacionDocente
    {
        private readonly IRepositorioEvaluacionDocente _repositorio;

        public EvaluacionDocenteServicio(IRepositorioEvaluacionDocente repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<object> ListarAsync(int? limite)
        {
            var lim = limite ?? 20;
            var (total, datos) = await _repositorio.ListarAsync(lim);
            return new { total, limite = lim, datos };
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

            var evaluacion = new EvaluacionDocente { Id = id };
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
