using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Servicios;

// Reglas de negocio de `beca` (relación uno a uno con estudios).
public class BecaServicio : IBecaServicio
{
    private const string MensajeFecha = "La fecha debe ser una fecha válida en formato YYYY-MM-DD.";

    private readonly IBecaRepositorio _repositorio;
    private readonly IEstudioRealizadoRepositorio _estudioRepositorio;

    public BecaServicio(
        IBecaRepositorio repositorio,
        IEstudioRealizadoRepositorio estudioRepositorio)
    {
        _repositorio = repositorio;
        _estudioRepositorio = estudioRepositorio;
    }

    public async Task<PagedResult<Beca>> ListarAsync(string? limite)
    {
        int limiteValidado = AyudasValidacion.Limite(limite);
        int total = await _repositorio.ContarActivosAsync();
        List<Beca> datos = await _repositorio.ObtenerTodosAsync(limiteValidado);

        return new PagedResult<Beca>
        {
            Total = total,
            Limite = limiteValidado,
            Datos = datos
        };
    }

    public async Task<Beca> ObtenerPorIdAsync(int estudios)
    {
        Beca? beca = await _repositorio.ObtenerPorIdAsync(estudios);

        if (beca is null)
        {
            throw new NoEncontradoExcepcion("No existe una beca para ese estudio.");
        }

        return beca;
    }

    public async Task<ResultadoCreacion<Beca>> CrearAsync(CrearBecaPeticion peticion)
    {
        var detalles = new List<DetalleValidacion>();

        AyudasValidacion.ObligatorioEntero(detalles, "estudios", peticion.Estudios);
        AyudasValidacion.ObligatorioTexto(detalles, "tipo", peticion.Tipo);
        AyudasValidacion.ObligatorioTexto(detalles, "institucion", peticion.Institucion);
        AyudasValidacion.ObligatorioTexto(detalles, "fechaInicio", peticion.FechaInicio);

        DateOnly? fechaInicio = AyudasValidacion.Fecha(detalles, "fechaInicio",
            peticion.FechaInicio, MensajeFecha);
        DateOnly? fechaFin = AyudasValidacion.Fecha(detalles, "fechaFin",
            peticion.FechaFin, MensajeFecha);
        AyudasValidacion.FechaFinNoAnterior(detalles, "fechaFin", fechaInicio, fechaFin);
        AyudasValidacion.NoEditableBooleano(detalles, "activo", peticion.Activo);

        AyudasValidacion.LanzarSiHayDetalles(detalles);

        int estudios = peticion.Estudios!.Value;
        await ValidarEstudioActivoAsync(estudios);

        var beca = new Beca
        {
            Estudios = estudios,
            Tipo = peticion.Tipo!,
            Institucion = peticion.Institucion!,
            FechaInicio = fechaInicio!.Value,
            FechaFin = fechaFin,
            Activo = true
        };

        ResultadoCreacion<Beca> resultado = await _repositorio.CrearAsync(beca);

        if (resultado.Estado == "existente")
        {
            throw new ConflictoExcepcion("Ya existe una beca activa para ese estudio.");
        }

        return resultado;
    }

    public async Task<Beca> ReemplazarAsync(int estudios, ReemplazarBecaPeticion peticion)
    {
        var detalles = new List<DetalleValidacion>();

        AyudasValidacion.ObligatorioTexto(detalles, "tipo", peticion.Tipo);
        AyudasValidacion.ObligatorioTexto(detalles, "institucion", peticion.Institucion);
        AyudasValidacion.ObligatorioTexto(detalles, "fechaInicio", peticion.FechaInicio);

        DateOnly? fechaInicio = AyudasValidacion.Fecha(detalles, "fechaInicio",
            peticion.FechaInicio, MensajeFecha);
        DateOnly? fechaFin = AyudasValidacion.Fecha(detalles, "fechaFin",
            peticion.FechaFin, MensajeFecha);
        AyudasValidacion.FechaFinNoAnterior(detalles, "fechaFin", fechaInicio, fechaFin);
        AyudasValidacion.NoEditableBooleano(detalles, "activo", peticion.Activo);
        AyudasValidacion.ClaveCoincideConUrl(detalles, "estudios", peticion.Estudios, estudios);

        AyudasValidacion.LanzarSiHayDetalles(detalles);

        _ = await ObtenerPorIdAsync(estudios);          // 404 si no existe/retirada
        await ValidarEstudioActivoAsync(estudios);

        var beca = new Beca
        {
            Estudios = estudios,
            Tipo = peticion.Tipo!,
            Institucion = peticion.Institucion!,
            FechaInicio = fechaInicio!.Value,
            FechaFin = fechaFin,                        // null aquí SÍ borra la fecha de fin
            Activo = true
        };

        int filas = await _repositorio.ReemplazarAsync(beca);
        if (filas == 0)
        {
            throw new NoEncontradoExcepcion("No existe una beca para ese estudio.");
        }

        return beca;
    }

    public async Task<Beca> ActualizarParcialAsync(
        int estudios, ActualizarBecaParcialPeticion peticion)
    {
        var detalles = new List<DetalleValidacion>();
        var campos = new List<string>();

        AyudasValidacion.NoEditableBooleano(detalles, "activo", peticion.Activo);
        AyudasValidacion.ClaveCoincideConUrl(detalles, "estudios", peticion.Estudios, estudios);

        if (peticion.Tipo is not null)
        {
            AyudasValidacion.ObligatorioTexto(detalles, "tipo", peticion.Tipo);
            campos.Add("tipo");
        }
        if (peticion.Institucion is not null)
        {
            AyudasValidacion.ObligatorioTexto(detalles, "institucion", peticion.Institucion);
            campos.Add("institucion");
        }

        DateOnly? fechaInicioEnviada = null;
        if (peticion.FechaInicio is not null)
        {
            AyudasValidacion.ObligatorioTexto(detalles, "fechaInicio", peticion.FechaInicio);
            fechaInicioEnviada = AyudasValidacion.Fecha(detalles, "fechaInicio",
                peticion.FechaInicio, MensajeFecha);
            campos.Add("fechaInicio");
        }

        DateOnly? fechaFinEnviada = null;
        if (peticion.FechaFin is not null)
        {
            fechaFinEnviada = AyudasValidacion.Fecha(detalles, "fechaFin",
                peticion.FechaFin, MensajeFecha);
            campos.Add("fechaFin");
        }

        if (campos.Count == 0)
        {
            detalles.Add(new DetalleValidacion("cuerpo",
                "La petición no contiene campos para actualizar."));
        }

        AyudasValidacion.LanzarSiHayDetalles(detalles);

        Beca existente = await ObtenerPorIdAsync(estudios);

        DateOnly fechaInicioEfectiva = fechaInicioEnviada ?? existente.FechaInicio;
        DateOnly? fechaFinEfectiva = fechaFinEnviada ?? existente.FechaFin;

        // La regla se comprueba sobre los valores EFECTIVOS si se tocó alguna fecha.
        AyudasValidacion.FechaFinNoAnterior(detalles, "fechaFin",
            fechaInicioEfectiva, fechaFinEfectiva);
        AyudasValidacion.LanzarSiHayDetalles(detalles);

        var actualizada = new Beca
        {
            Estudios = existente.Estudios,
            Tipo = peticion.Tipo ?? existente.Tipo,
            Institucion = peticion.Institucion ?? existente.Institucion,
            FechaInicio = fechaInicioEfectiva,
            FechaFin = fechaFinEfectiva,
            Activo = existente.Activo
        };

        int filas = await _repositorio.ActualizarParcialAsync(actualizada, campos);
        if (filas == 0)
        {
            throw new NoEncontradoExcepcion("No existe una beca para ese estudio.");
        }

        return actualizada;
    }

    public async Task RetirarAsync(int estudios)
    {
        int filas = await _repositorio.RetirarAsync(estudios);

        if (filas == 0)
        {
            throw new NoEncontradoExcepcion("No existe una beca para ese estudio.");
        }
    }

    private async Task ValidarEstudioActivoAsync(int estudios)
    {
        if (!await _estudioRepositorio.ExisteActivoAsync(estudios))
        {
            throw new ConflictoExcepcion("El estudio no existe o está retirado.");
        }
    }
}
