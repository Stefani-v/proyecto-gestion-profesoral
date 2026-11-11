using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Servicios;

// Reglas de negocio de `estudios_realizados` (2_spec.md y 6_contracts.md).
// Valida y delega en repositorios; no conoce HTTP ni el motor de datos.
public class EstudioRealizadoServicio : IEstudioRealizadoServicio
{
    // Los cuatro valores permitidos por la spec para `tipo`.
    private static readonly string[] TiposPermitidos =
        { "pregrado", "especializacion", "maestria", "doctorado" };

    private readonly IEstudioRealizadoRepositorio _repositorio;

    // Los hijos se consultan aquí para el detalle (apoyo y beca) y para el
    // 409 del retiro (los tres, incluido estudio_ac).
    private readonly IApoyoProfesoralRepositorio _apoyoRepositorio;
    private readonly IBecaRepositorio _becaRepositorio;
    private readonly IEstudioAcRepositorio _estudioAcRepositorio;
    private readonly IRepositorioDocente _docentes;

    public EstudioRealizadoServicio(
        IEstudioRealizadoRepositorio repositorio,
        IApoyoProfesoralRepositorio apoyoRepositorio,
        IBecaRepositorio becaRepositorio,
        IEstudioAcRepositorio estudioAcRepositorio,
        IRepositorioDocente docentes)
    {
        _repositorio = repositorio;
        _apoyoRepositorio = apoyoRepositorio;
        _becaRepositorio = becaRepositorio;
        _estudioAcRepositorio = estudioAcRepositorio;
        _docentes = docentes;
    }

    // ------------------------------------------------------------------
    // GET — listado paginado (global y por docente)
    // ------------------------------------------------------------------
    public async Task<PagedResult<EstudioRealizado>> ListarAsync(string? limite)
    {
        int limiteValidado = AyudasValidacion.Limite(limite);
        int total = await _repositorio.ContarActivosAsync();
        List<EstudioRealizado> datos = await _repositorio.ObtenerTodosAsync(limiteValidado);

        return new PagedResult<EstudioRealizado>
        {
            Total = total,
            Limite = limiteValidado,
            Datos = datos
        };
    }

    public async Task<PagedResult<EstudioRealizadoDetalle>> ListarPorDocenteAsync(
        int cedula, string? limite)
    {
        int limiteValidado = AyudasValidacion.Limite(limite);

        if (!await _docentes.ExisteActivoAsync(cedula))
        {
            throw new NoEncontradoExcepcion("Docente no encontrado.");
        }

        int total = await _repositorio.ContarActivosAsync(cedula);
        List<EstudioRealizado> datos = await _repositorio.ObtenerTodosAsync(limiteValidado, cedula);

        // El contrato del detalle del docente incluye apoyo y beca en cada fila.
        var detalles = new List<EstudioRealizadoDetalle>(datos.Count);
        foreach (EstudioRealizado estudio in datos)
        {
            detalles.Add(await DetallarAsync(estudio));
        }

        return new PagedResult<EstudioRealizadoDetalle>
        {
            Total = total,
            Limite = limiteValidado,
            Datos = detalles
        };
    }

    // Detalle completo del docente (GET /api/docentes/{cedula}): sin tope de
    // página, igual que las otras tres colecciones del detalle.
    public async Task<List<EstudioRealizadoDetalle>> ListarTodosPorDocenteAsync(int cedula)
    {
        if (!await _docentes.ExisteActivoAsync(cedula))
        {
            throw new NoEncontradoExcepcion("Docente no encontrado.");
        }

        List<EstudioRealizado> datos = await _repositorio.ObtenerTodosAsync(int.MaxValue, cedula);

        var detalles = new List<EstudioRealizadoDetalle>(datos.Count);
        foreach (EstudioRealizado estudio in datos)
        {
            detalles.Add(await DetallarAsync(estudio));
        }

        return detalles;
    }

    // ------------------------------------------------------------------
    // GET por id — 200 o 404, con apoyo y beca
    // ------------------------------------------------------------------
    public async Task<EstudioRealizadoDetalle> ObtenerPorIdAsync(int id)
    {
        EstudioRealizado estudio = await ObtenerBaseAsync(id);
        return await DetallarAsync(estudio);
    }

    private async Task<EstudioRealizado> ObtenerBaseAsync(int id)
    {
        EstudioRealizado? estudio = await _repositorio.ObtenerPorIdAsync(id);

        if (estudio is null)
        {
            throw new NoEncontradoExcepcion("No existe un estudio realizado con ese id.");
        }

        return estudio;
    }

    // Copia el estudio base y le cuelga las dos relaciones uno a uno. Se usa un
    // modelo derivado para que los listados NO expongan estas claves, mientras
    // el detalle las muestra siempre (con el objeto o con null).
    private async Task<EstudioRealizadoDetalle> DetallarAsync(EstudioRealizado estudio)
    {
        EstudioRealizadoDetalle detalle = EstudioRealizadoDetalle.Desde(estudio);
        detalle.ApoyoProfesoral = await _apoyoRepositorio.ObtenerPorIdAsync(estudio.Id);
        detalle.Beca = await _becaRepositorio.ObtenerPorIdAsync(estudio.Id);
        return detalle;
    }

    // ------------------------------------------------------------------
    // POST — crear un estudio
    // ------------------------------------------------------------------
    public async Task<EstudioRealizado> CrearAsync(CrearEstudioRealizadoPeticion peticion)
    {
        var detalles = new List<DetalleValidacion>();

        DateOnly? fecha = ValidarCompletos(detalles, peticion, peticion.Docente, "");
        AyudasValidacion.LanzarSiHayDetalles(detalles);

        EstudioRealizado estudio = Construir(peticion, peticion.Docente!.Value, fecha!.Value);
        estudio.Id = await _repositorio.CrearAsync(estudio);
        return estudio;
    }

    // ------------------------------------------------------------------
    // POST anidado — varias filas en una sola transacción
    // ------------------------------------------------------------------
    public async Task<List<EstudioRealizado>> CrearLoteAsync(
        int cedula, CrearEstudiosRealizadosLotePeticion peticion)
    {
        var detalles = new List<DetalleValidacion>();

        if (peticion.Filas is null || peticion.Filas.Count == 0)
        {
            detalles.Add(new DetalleValidacion("filas",
                "El campo filas debe traer al menos un estudio."));
            AyudasValidacion.LanzarSiHayDetalles(detalles);
        }

        List<CrearEstudioRealizadoFilaPeticion> filas = peticion.Filas!;
        var fechas = new DateOnly?[filas.Count];

        // Se validan TODAS antes de escribir: una fila inválida = 422 y no se
        // guarda ninguna (el repositorio además usa una transacción).
        for (int i = 0; i < filas.Count; i++)
        {
            fechas[i] = ValidarCompletos(detalles, filas[i], cedula, $"filas[{i}].");
        }

        AyudasValidacion.LanzarSiHayDetalles(detalles);

        var estudios = new List<EstudioRealizado>(filas.Count);
        for (int i = 0; i < filas.Count; i++)
        {
            estudios.Add(Construir(filas[i], cedula, fechas[i]!.Value));
        }

        return await _repositorio.CrearLoteAsync(cedula, estudios);
    }

    // ------------------------------------------------------------------
    // PUT — reemplazo completo
    // ------------------------------------------------------------------
    public async Task<EstudioRealizado> ReemplazarAsync(
        int id, ReemplazarEstudioRealizadoPeticion peticion)
    {
        var detalles = new List<DetalleValidacion>();

        AyudasValidacion.NoEditableEntero(detalles, "id", peticion.Id);
        DateOnly? fecha = ValidarCompletos(detalles, peticion, peticion.Docente, "");
        AyudasValidacion.LanzarSiHayDetalles(detalles);

        EstudioRealizado estudio = Construir(peticion, peticion.Docente!.Value, fecha!.Value);
        estudio.Id = id;

        int filas = await _repositorio.ReemplazarAsync(estudio);
        if (filas == 0)
        {
            throw new NoEncontradoExcepcion("No existe un estudio realizado con ese id.");
        }

        return estudio;
    }

    // ------------------------------------------------------------------
    // PATCH — corrección parcial
    // ------------------------------------------------------------------
    public async Task<EstudioRealizado> ActualizarParcialAsync(
        int id, ActualizarEstudioRealizadoParcialPeticion peticion)
    {
        var detalles = new List<DetalleValidacion>();
        var campos = new List<string>();

        DateOnly? fechaEnviada = ValidarParciales(detalles, peticion, campos, "");

        if (campos.Count == 0)
        {
            detalles.Add(new DetalleValidacion("cuerpo",
                "La petición no contiene campos para actualizar."));
        }

        AyudasValidacion.LanzarSiHayDetalles(detalles);

        EstudioRealizado existente = await ObtenerBaseAsync(id);

        var actualizado = new EstudioRealizado
        {
            Id = existente.Id,
            Titulo = peticion.Titulo ?? existente.Titulo,
            Universidad = peticion.Universidad ?? existente.Universidad,
            Fecha = fechaEnviada ?? existente.Fecha,
            Tipo = peticion.Tipo ?? existente.Tipo,
            Ciudad = peticion.Ciudad ?? existente.Ciudad,
            Docente = peticion.Docente ?? existente.Docente,
            InsAcreditada = peticion.InsAcreditada ?? existente.InsAcreditada,
            Metodologia = peticion.Metodologia ?? existente.Metodologia,
            PerfilEgresado = peticion.PerfilEgresado ?? existente.PerfilEgresado,
            Pais = peticion.Pais ?? existente.Pais,
            Activo = existente.Activo       // un PATCH jamás cambia el estado lógico
        };

        int filas = await _repositorio.ActualizarParcialAsync(actualizado, campos);
        if (filas == 0)
        {
            throw new NoEncontradoExcepcion("No existe un estudio realizado con ese id.");
        }

        return actualizado;
    }

    // ------------------------------------------------------------------
    // DELETE — retirar (409 si tiene hijos activos)
    // ------------------------------------------------------------------
    public async Task RetirarAsync(int id)
    {
        // La regla de negocio vive aquí, no en el SP: el maestro no se retira
        // mientras tenga apoyo, beca o áreas activas.
        bool tieneHijosActivos =
            await _apoyoRepositorio.ExisteActivoAsync(id) ||
            await _becaRepositorio.ExisteActivoAsync(id) ||
            await _estudioAcRepositorio.ExisteActivoAsync(id);

        if (tieneHijosActivos)
        {
            throw new ConflictoExcepcion(
                "No se puede retirar el estudio porque tiene información activa asociada.");
        }

        int filas = await _repositorio.RetirarAsync(id);
        if (filas == 0)
        {
            throw new NoEncontradoExcepcion("No existe un estudio realizado con ese id.");
        }
    }

    // ==================================================================
    // Validación y armado del modelo
    // ==================================================================

    private static DateOnly? ValidarCompletos(List<DetalleValidacion> detalles,
        EstudioRealizadoCamposPeticion peticion, int? docente, string prefijo)
    {
        AyudasValidacion.ObligatorioTexto(detalles, prefijo + "titulo", peticion.Titulo);
        AyudasValidacion.ObligatorioTexto(detalles, prefijo + "universidad", peticion.Universidad);
        AyudasValidacion.ObligatorioTexto(detalles, prefijo + "fecha", peticion.Fecha);
        AyudasValidacion.ObligatorioTexto(detalles, prefijo + "tipo", peticion.Tipo);
        AyudasValidacion.ObligatorioTexto(detalles, prefijo + "ciudad", peticion.Ciudad);
        AyudasValidacion.ObligatorioEntero(detalles, prefijo + "docente", docente);
        AyudasValidacion.ObligatorioBooleano(detalles, prefijo + "insAcreditada", peticion.InsAcreditada);
        AyudasValidacion.ObligatorioTexto(detalles, prefijo + "metodologia", peticion.Metodologia);
        AyudasValidacion.ObligatorioTexto(detalles, prefijo + "perfilEgresado", peticion.PerfilEgresado);
        AyudasValidacion.ObligatorioTexto(detalles, prefijo + "pais", peticion.Pais);
        AyudasValidacion.NoEditableBooleano(detalles, prefijo + "activo", peticion.Activo);

        ValidarTipo(detalles, prefijo + "tipo", peticion.Tipo);

        return AyudasValidacion.Fecha(detalles, prefijo + "fecha", peticion.Fecha,
            "La fecha debe ser una fecha válida en formato YYYY-MM-DD.");
    }

    private static DateOnly? ValidarParciales(List<DetalleValidacion> detalles,
        ActualizarEstudioRealizadoParcialPeticion peticion, List<string> campos, string prefijo)
    {
        AyudasValidacion.NoEditableEntero(detalles, prefijo + "id", peticion.Id);
        AyudasValidacion.NoEditableBooleano(detalles, prefijo + "activo", peticion.Activo);

        if (peticion.Titulo is not null)
        {
            AyudasValidacion.ObligatorioTexto(detalles, prefijo + "titulo", peticion.Titulo);
            campos.Add("titulo");
        }
        if (peticion.Universidad is not null)
        {
            AyudasValidacion.ObligatorioTexto(detalles, prefijo + "universidad", peticion.Universidad);
            campos.Add("universidad");
        }

        DateOnly? fecha = null;
        if (peticion.Fecha is not null)
        {
            AyudasValidacion.ObligatorioTexto(detalles, prefijo + "fecha", peticion.Fecha);
            fecha = AyudasValidacion.Fecha(detalles, prefijo + "fecha", peticion.Fecha,
                "La fecha debe ser una fecha válida en formato YYYY-MM-DD.");
            campos.Add("fecha");
        }

        if (peticion.Tipo is not null)
        {
            ValidarTipo(detalles, prefijo + "tipo", peticion.Tipo);
            campos.Add("tipo");
        }
        if (peticion.Ciudad is not null)
        {
            AyudasValidacion.ObligatorioTexto(detalles, prefijo + "ciudad", peticion.Ciudad);
            campos.Add("ciudad");
        }
        if (peticion.Docente is not null)
        {
            AyudasValidacion.ObligatorioEntero(detalles, prefijo + "docente", peticion.Docente);
            campos.Add("docente");
        }
        if (peticion.InsAcreditada is not null)
        {
            campos.Add("insAcreditada");
        }
        if (peticion.Metodologia is not null)
        {
            AyudasValidacion.ObligatorioTexto(detalles, prefijo + "metodologia", peticion.Metodologia);
            campos.Add("metodologia");
        }
        if (peticion.PerfilEgresado is not null)
        {
            AyudasValidacion.ObligatorioTexto(detalles, prefijo + "perfilEgresado", peticion.PerfilEgresado);
            campos.Add("perfilEgresado");
        }
        if (peticion.Pais is not null)
        {
            AyudasValidacion.ObligatorioTexto(detalles, prefijo + "pais", peticion.Pais);
            campos.Add("pais");
        }

        return fecha;
    }

    private static void ValidarTipo(List<DetalleValidacion> detalles, string campo, string? tipo)
    {
        if (string.IsNullOrWhiteSpace(tipo))
        {
            return;   // vacío: ya lo reportó ObligatorioTexto
        }

        if (!TiposPermitidos.Contains(tipo))
        {
            detalles.Add(new DetalleValidacion(campo,
                "El tipo debe ser pregrado, especializacion, maestria o doctorado."));
        }
    }

    private static EstudioRealizado Construir(
        EstudioRealizadoCamposPeticion peticion, int docente, DateOnly fecha)
    {
        return new EstudioRealizado
        {
            Titulo = peticion.Titulo!,
            Universidad = peticion.Universidad!,
            Fecha = fecha,
            Tipo = peticion.Tipo!,
            Ciudad = peticion.Ciudad!,
            Docente = docente,
            InsAcreditada = peticion.InsAcreditada!.Value,
            Metodologia = peticion.Metodologia!,
            PerfilEgresado = peticion.PerfilEgresado!,
            Pais = peticion.Pais!,
            Activo = true
        };
    }
}
