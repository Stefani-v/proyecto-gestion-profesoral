using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Servicios
{
    public class ReconocimientoServicio : IServicioReconocimiento
    {
        private readonly IRepositorioReconocimiento _repositorio;
        private readonly IRepositorioDocente _docentes;

        public ReconocimientoServicio(
            IRepositorioReconocimiento repositorio,
            IRepositorioDocente docentes)
        {
            _repositorio = repositorio;
            _docentes = docentes;
        }

        public async Task<PagedResult<Reconocimiento>> ListarAsync(string? limite)
        {
            int lim = AyudasValidacion.Limite(limite);
            var (total, datos) = await _repositorio.ListarAsync(lim);
            return new PagedResult<Reconocimiento>
            {
                Total = total,
                Limite = lim,
                Datos = datos.ToList()
            };
        }

        public async Task<PagedResult<Reconocimiento>> ListarPorDocenteAsync(
            int cedula, string? limite)
        {
            int lim = AyudasValidacion.Limite(limite);

            if (!await _docentes.ExisteActivoAsync(cedula))
            {
                throw new NoEncontradoExcepcion("Docente no encontrado.");
            }

            var (total, datos) = await _repositorio.ListarPorDocenteAsync(cedula, lim);
            return new PagedResult<Reconocimiento>
            {
                Total = total,
                Limite = lim,
                Datos = datos.ToList()
            };
        }

        public async Task<List<Reconocimiento>> CrearLoteAsync(
            int cedula, CrearReconocimientosLotePeticion peticion)
        {
            var detalles = new List<DetalleValidacion>();

            if (peticion.Filas is null || peticion.Filas.Count == 0)
            {
                detalles.Add(new DetalleValidacion("filas",
                    "El campo filas debe traer al menos un reconocimiento."));
                AyudasValidacion.LanzarSiHayDetalles(detalles);
            }

            var filas = peticion.Filas!;
            var reconocimientos = new List<Reconocimiento>(filas.Count);

            for (int i = 0; i < filas.Count; i++)
            {
                string prefijo = $"filas[{i}].";
                CrearReconocimientoFilaPeticion fila = filas[i];

                AyudasValidacion.ObligatorioTexto(detalles, prefijo + "tipo", fila.Tipo);
                AyudasValidacion.ObligatorioTexto(detalles, prefijo + "fecha", fila.Fecha);
                AyudasValidacion.ObligatorioTexto(detalles, prefijo + "institucion", fila.Institucion);
                AyudasValidacion.ObligatorioTexto(detalles, prefijo + "nombre", fila.Nombre);
                AyudasValidacion.ObligatorioTexto(detalles, prefijo + "ambito", fila.Ambito);

                AyudasValidacion.Fecha(detalles, prefijo + "fecha", fila.Fecha,
                    "La fecha debe tener formato YYYY-MM-DD.");

                reconocimientos.Add(new Reconocimiento
                {
                    Tipo = fila.Tipo ?? string.Empty,
                    Fecha = fila.Fecha ?? string.Empty,
                    Institucion = fila.Institucion ?? string.Empty,
                    Nombre = fila.Nombre ?? string.Empty,
                    Ambito = fila.Ambito ?? string.Empty,
                    Docente = cedula
                });
            }

            AyudasValidacion.LanzarSiHayDetalles(detalles);

            try
            {
                return await _repositorio.CrearLoteAsync(cedula, reconocimientos);
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
            {
                throw new ConflictoExcepcion("El docente no existe o está retirado.");
            }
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

            var reconocimiento = existente;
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
                if (camposActualizar.Count == 0)
            {
                throw new ValidacionExcepcion("No se enviaron campos editables.");
            }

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
