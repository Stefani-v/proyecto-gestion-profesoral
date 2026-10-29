using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Servicios
{
    public class ReconocimientoServicio : IServicioReconocimiento
    {
        private readonly IRepositorioReconocimiento _repositorio;

        public ReconocimientoServicio(IRepositorioReconocimiento repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<object> ListarAsync(int? limite)
        {
            var lim = limite ?? 20;
            var (total, datos) = await _repositorio.ListarAsync(lim);
            return new { total, limite = lim, datos };
        }

        public async Task<Reconocimiento> ObtenerPorIdAsync(int id)
        {
            var r = await _repositorio.ObtenerPorIdAsync(id);
            if (r == null) throw new NoEncontradoExcepcion("Reconocimiento no encontrado.");
            return r;
        }

        public async Task<Reconocimiento> CrearAsync(Reconocimiento reconocimiento)
        {
            Validar(reconocimiento);
            try
            {
                var id = await _repositorio.CrearAsync(reconocimiento);
                return await _repositorio.ObtenerPorIdAsync(id) ?? new Reconocimiento { Id = id, Tipo = reconocimiento.Tipo, Fecha = reconocimiento.Fecha, Institucion = reconocimiento.Institucion, Nombre = reconocimiento.Nombre, Ambito = reconocimiento.Ambito, Docente = reconocimiento.Docente, Activo = true };
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
            {
                throw new ConflictoExcepcion("El docente no existe o está retirado.");
            }
        }

        public async Task<Reconocimiento> ReemplazarAsync(int id, Reconocimiento reconocimiento)
        {
            reconocimiento.Id = id;
            Validar(reconocimiento);
            var existente = await _repositorio.ObtenerPorIdAsync(id);
            if (existente == null) throw new NoEncontradoExcepcion("Reconocimiento no encontrado.");
            try
            {
                await _repositorio.ReemplazarAsync(reconocimiento);
                return await _repositorio.ObtenerPorIdAsync(id) ?? reconocimiento;
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
            {
                throw new ConflictoExcepcion("El docente no existe o está retirado.");
            }
        }

        public async Task<Reconocimiento> ActualizarParcialAsync(int id, Dictionary<string, object?> campos)
        {
            if (campos == null || campos.Count == 0) throw new ValidacionExcepcion("El cuerpo de la petición no puede estar vacío.");
            var existente = await _repositorio.ObtenerPorIdAsync(id);
            if (existente == null) throw new NoEncontradoExcepcion("Reconocimiento no encontrado.");

            var reconocimiento = new Reconocimiento { Id = id };
            var camposActualizar = new List<string>();

            foreach (var kv in campos)
            {
                var key = kv.Key.Replace("_", "").ToLower();
                switch (key)
                {
                    case "tipo": reconocimiento.Tipo = kv.Value?.ToString() ?? ""; camposActualizar.Add("tipo"); break;
                    case "fecha": reconocimiento.Fecha = kv.Value?.ToString() ?? ""; camposActualizar.Add("fecha"); break;
                    case "institucion": reconocimiento.Institucion = kv.Value?.ToString() ?? ""; camposActualizar.Add("institucion"); break;
                    case "nombre": reconocimiento.Nombre = kv.Value?.ToString() ?? ""; camposActualizar.Add("nombre"); break;
                    case "ambito": reconocimiento.Ambito = kv.Value?.ToString() ?? ""; camposActualizar.Add("ambito"); break;
                    case "docente": if (int.TryParse(kv.Value?.ToString(), out var d)) { reconocimiento.Docente = d; camposActualizar.Add("docente"); } else throw new ValidacionExcepcion("docente debe ser entero."); break;
                }
            }

            try
            {
                await _repositorio.ActualizarParcialAsync(reconocimiento, camposActualizar);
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
            if (existente == null) throw new NoEncontradoExcepcion("Reconocimiento no encontrado.");
            var filas = await _repositorio.RetirarAsync(id);
            if (filas == 0) throw new NoEncontradoExcepcion("Reconocimiento no encontrado.");
        }

        private void Validar(Reconocimiento r)
        {
            if (string.IsNullOrWhiteSpace(r.Tipo)) throw new ValidacionExcepcion("tipo es obligatorio.");
            if (string.IsNullOrWhiteSpace(r.Fecha)) throw new ValidacionExcepcion("fecha es obligatorio.");
            if (string.IsNullOrWhiteSpace(r.Institucion)) throw new ValidacionExcepcion("institucion es obligatorio.");
            if (string.IsNullOrWhiteSpace(r.Nombre)) throw new ValidacionExcepcion("nombre es obligatorio.");
            if (string.IsNullOrWhiteSpace(r.Ambito)) throw new ValidacionExcepcion("ambito es obligatorio.");
            if (!DateTime.TryParse(r.Fecha, out var f) || f.ToString("yyyy-MM-dd") != r.Fecha) throw new ValidacionExcepcion("fecha debe tener formato YYYY-MM-DD.");
        }
    }
}
