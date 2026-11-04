using System.Text.Json;
using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Servicios
{
    public class DocenteServicio : IServicioDocente
    {
        private readonly IRepositorioDocente _repositorio;
        private readonly IEstudioRealizadoServicio _estudios;
        private readonly IRepositorioEvaluacionDocente _evaluaciones;
        private readonly IRepositorioExperiencia _experiencias;
        private readonly IRepositorioReconocimiento _reconocimientos;

        public DocenteServicio(
            IRepositorioDocente repositorio,
            IEstudioRealizadoServicio estudios,
            IRepositorioEvaluacionDocente evaluaciones,
            IRepositorioExperiencia experiencias,
            IRepositorioReconocimiento reconocimientos)
        {
            _repositorio = repositorio;
            _estudios = estudios;
            _evaluaciones = evaluaciones;
            _experiencias = experiencias;
            _reconocimientos = reconocimientos;
        }

        public async Task<PagedResult<Docente>> ListarAsync(string? limite)
        {
            int lim = AyudasValidacion.Limite(limite);
            var (total, datos) = await _repositorio.ListarAsync(lim);
            return new PagedResult<Docente>
            {
                Total = total,
                Limite = lim,
                Datos = datos.ToList()
            };
        }

        public async Task<DocenteDetalle> ObtenerPorCedulaAsync(int cedula)
        {
            var docente = await _repositorio.ObtenerPorCedulaAsync(cedula);
            if (docente == null) throw new NoEncontradoExcepcion("Docente no encontrado.");

            var estudios = await _estudios.ListarPorDocenteAsync(cedula, "100");
            var evaluaciones = await _evaluaciones.ListarPorDocenteAsync(cedula, int.MaxValue);
            var experiencias = await _experiencias.ListarPorDocenteAsync(cedula, int.MaxValue);
            var reconocimientos = await _reconocimientos.ListarPorDocenteAsync(cedula, int.MaxValue);

            return new DocenteDetalle
            {
                Cedula = docente.Cedula,
                Nombres = docente.Nombres,
                Apellidos = docente.Apellidos,
                Genero = docente.Genero,
                Cargo = docente.Cargo,
                FechaNacimiento = docente.FechaNacimiento,
                Correo = docente.Correo,
                Telefono = docente.Telefono,
                UrlCvlac = docente.UrlCvlac,
                FechaActualizacion = docente.FechaActualizacion,
                Escalafon = docente.Escalafon,
                Perfil = docente.Perfil,
                CatMinciencia = docente.CatMinciencia,
                ConvMinciencia = docente.ConvMinciencia,
                Nacionalidad = docente.Nacionalidad,
                LineaInvestigacionPrincipal = docente.LineaInvestigacionPrincipal,
                TotalEstudios = docente.TotalEstudios,
                Activo = docente.Activo,
                EstudiosRealizados = estudios.Datos,
                EvaluacionesDocente = evaluaciones.datos.ToList(),
                Experiencias = experiencias.datos.ToList(),
                Reconocimientos = reconocimientos.datos.ToList()
            };
        }

        public async Task<Docente> CrearAsync(Docente docente)
        {
            ValidarDocente(docente, requiereFechaActualizacion: false);
            if (await _repositorio.ExisteCedulaActivaORetiradaAsync(docente.Cedula))
            {
                throw new ConflictoExcepcion("Ya existe un docente registrado con el número de cédula proporcionado.");
            }
            if (docente.LineaInvestigacionPrincipal.HasValue && docente.LineaInvestigacionPrincipal.Value == 0)
            {
                docente.LineaInvestigacionPrincipal = null;
            }
            if (string.IsNullOrWhiteSpace(docente.FechaActualizacion))
            {
                docente.FechaActualizacion = DateTime.UtcNow.ToString("yyyy-MM-dd");
            }
            docente.Activo = true;
            docente.TotalEstudios = 0;
            try
            {
                await _repositorio.CrearAsync(docente);
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
            {
                throw new ConflictoExcepcion("La línea de investigación indicada no existe.");
            }
            return await _repositorio.ObtenerPorCedulaAsync(docente.Cedula) ?? docente;
        }

        public async Task<Docente> ReemplazarAsync(int cedula, Docente docente)
        {
            if (cedula != docente.Cedula) throw new ValidacionExcepcion("La cédula de la URL no coincide con la del cuerpo.");
            ValidarDocente(docente, requiereFechaActualizacion: true);
            var existente = await _repositorio.ObtenerPorCedulaAsync(cedula);
            if (existente == null) throw new NoEncontradoExcepcion("Docente no encontrado.");
            await _repositorio.ReemplazarAsync(docente);
            return await _repositorio.ObtenerPorCedulaAsync(cedula) ?? docente;
        }

        public async Task<Docente> ActualizarParcialAsync(int cedula, Dictionary<string, object?> campos)
        {
            if (campos == null || campos.Count == 0) throw new ValidacionExcepcion("El cuerpo de la petición no puede estar vacío.");
            var existente = await _repositorio.ObtenerPorCedulaAsync(cedula);
            if (existente == null) throw new NoEncontradoExcepcion("Docente no encontrado.");

            var docente = existente;
            var camposActualizar = new List<string>();

            foreach (var kv in campos)
            {
                var key = kv.Key.Replace("_", "").ToLower();
                switch (key)
                {
                    case "nombres": docente.Nombres = kv.Value?.ToString() ?? ""; camposActualizar.Add("nombres"); break;
                    case "apellidos": docente.Apellidos = kv.Value?.ToString() ?? ""; camposActualizar.Add("apellidos"); break;
                    case "genero": docente.Genero = kv.Value?.ToString() ?? ""; camposActualizar.Add("genero"); break;
                    case "cargo": docente.Cargo = kv.Value?.ToString() ?? ""; camposActualizar.Add("cargo"); break;
                    case "fechanacimiento": docente.FechaNacimiento = kv.Value?.ToString() ?? ""; camposActualizar.Add("fechanacimiento"); break;
                    case "correo": docente.Correo = kv.Value?.ToString() ?? ""; camposActualizar.Add("correo"); break;
                    case "telefono": docente.Telefono = kv.Value?.ToString() ?? ""; camposActualizar.Add("telefono"); break;
                    case "urlcvlac": docente.UrlCvlac = kv.Value?.ToString() ?? ""; camposActualizar.Add("urlcvlac"); break;
                    case "fechaactualizacion": docente.FechaActualizacion = kv.Value?.ToString() ?? ""; camposActualizar.Add("fechaactualizacion"); break;
                    case "escalafon": docente.Escalafon = kv.Value?.ToString() ?? ""; camposActualizar.Add("escalafon"); break;
                    case "perfil": docente.Perfil = kv.Value?.ToString() ?? ""; camposActualizar.Add("perfil"); break;
                    case "catminciencia": docente.CatMinciencia = kv.Value?.ToString(); camposActualizar.Add("catminciencia"); break;
                    case "convminciencia": docente.ConvMinciencia = kv.Value?.ToString() ?? ""; camposActualizar.Add("convminciencia"); break;
                    case "nacionalidad": docente.Nacionalidad = kv.Value?.ToString() ?? ""; camposActualizar.Add("nacionalidad"); break;
                    case "lineainvestigacionprincipal": 
                        if (kv.Value == null) { docente.LineaInvestigacionPrincipal = null; }
                        else if (int.TryParse(kv.Value.ToString(), out var lip)) { docente.LineaInvestigacionPrincipal = lip; }
                        else { throw new ValidacionExcepcion("lineaInvestigacionPrincipal debe ser un entero."); }
                        camposActualizar.Add("lineainvestigacionprincipal"); 
                        break;
                }
            }

            if (camposActualizar.Count == 0)
            {
                throw new ValidacionExcepcion("No se enviaron campos editables.");
            }

            await _repositorio.ActualizarParcialAsync(docente, camposActualizar);
            return await _repositorio.ObtenerPorCedulaAsync(cedula) ?? existente;
        }

        public async Task EliminarAsync(int cedula)
        {
            var existente = await _repositorio.ObtenerPorCedulaAsync(cedula);
            if (existente == null) throw new NoEncontradoExcepcion("Docente no encontrado.");
            // Las asociaciones activas las valida sp_eliminar_docente (THROW 50000).
            var filas = await _repositorio.RetirarAsync(cedula);
            if (filas == 0) throw new NoEncontradoExcepcion("Docente no encontrado.");
        }

        private void ValidarDocente(Docente docente, bool requiereFechaActualizacion)
        {
            if (string.IsNullOrWhiteSpace(docente.Nombres)) throw new ValidacionExcepcion("nombres es obligatorio.");
            if (string.IsNullOrWhiteSpace(docente.Apellidos)) throw new ValidacionExcepcion("apellidos es obligatorio.");
            if (string.IsNullOrWhiteSpace(docente.Genero)) throw new ValidacionExcepcion("genero es obligatorio.");
            if (string.IsNullOrWhiteSpace(docente.Cargo)) throw new ValidacionExcepcion("cargo es obligatorio.");
            if (string.IsNullOrWhiteSpace(docente.FechaNacimiento)) throw new ValidacionExcepcion("fechaNacimiento es obligatorio.");
            if (string.IsNullOrWhiteSpace(docente.Correo)) throw new ValidacionExcepcion("correo es obligatorio.");
            if (string.IsNullOrWhiteSpace(docente.Telefono)) throw new ValidacionExcepcion("telefono es obligatorio.");
            if (string.IsNullOrWhiteSpace(docente.UrlCvlac)) throw new ValidacionExcepcion("urlCvlac es obligatorio.");
            if (requiereFechaActualizacion && string.IsNullOrWhiteSpace(docente.FechaActualizacion)) throw new ValidacionExcepcion("fechaActualizacion es obligatoria.");
            if (string.IsNullOrWhiteSpace(docente.Escalafon)) throw new ValidacionExcepcion("escalafon es obligatorio.");
            if (string.IsNullOrWhiteSpace(docente.Perfil)) throw new ValidacionExcepcion("perfil es obligatorio.");
            if (string.IsNullOrWhiteSpace(docente.ConvMinciencia)) throw new ValidacionExcepcion("convMinciencia es obligatorio.");
            if (string.IsNullOrWhiteSpace(docente.Nacionalidad)) throw new ValidacionExcepcion("nacionalidad es obligatorio.");

            if (!DateTime.TryParse(docente.FechaNacimiento, out var fn) || fn.ToString("yyyy-MM-dd") != docente.FechaNacimiento) throw new ValidacionExcepcion("fechaNacimiento debe tener formato YYYY-MM-DD.");
            if (fn > DateTime.Today) throw new ValidacionExcepcion("fechaNacimiento no puede ser futura.");

            if (!string.IsNullOrWhiteSpace(docente.FechaActualizacion))
            {
                if (!DateTime.TryParse(docente.FechaActualizacion, out var fa) || fa.ToString("yyyy-MM-dd") != docente.FechaActualizacion) throw new ValidacionExcepcion("fechaActualizacion debe tener formato YYYY-MM-DD.");
            }
        }
    }
}
