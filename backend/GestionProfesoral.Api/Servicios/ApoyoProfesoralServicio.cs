using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Servicios;

// Reglas de negocio de `apoyo_profesoral` (relación uno a uno).
public class ApoyoProfesoralServicio : IApoyoProfesoralServicio
{
    private readonly IApoyoProfesoralRepositorio _repositorio;
    private readonly IEstudioRealizadoRepositorio _estudioRepositorio;

    public ApoyoProfesoralServicio(
        IApoyoProfesoralRepositorio repositorio,
        IEstudioRealizadoRepositorio estudioRepositorio)
    {
        _repositorio = repositorio;
        _estudioRepositorio = estudioRepositorio;
    }

    public async Task<PagedResult<ApoyoProfesoral>> ListarAsync(string? limite)
    {
        int limiteValidado = AyudasValidacion.Limite(limite);
        int total = await _repositorio.ContarActivosAsync();
        List<ApoyoProfesoral> datos = await _repositorio.ObtenerTodosAsync(limiteValidado);

        return new PagedResult<ApoyoProfesoral>
        {
            Total = total,
            Limite = limiteValidado,
            Datos = datos
        };
    }

    public async Task<ApoyoProfesoral> ObtenerPorIdAsync(int estudios)
    {
        ApoyoProfesoral? apoyo = await _repositorio.ObtenerPorIdAsync(estudios);

        if (apoyo is null)
        {
            throw new NoEncontradoExcepcion("No existe un apoyo profesoral para ese estudio.");
        }

        return apoyo;
    }

    public async Task<ResultadoCreacion<ApoyoProfesoral>> CrearAsync(
        CrearApoyoProfesoralPeticion peticion)
    {
        var detalles = new List<DetalleValidacion>();

        AyudasValidacion.ObligatorioEntero(detalles, "estudios", peticion.Estudios);
        AyudasValidacion.ObligatorioBooleano(detalles, "conApoyo", peticion.ConApoyo);
        AyudasValidacion.ObligatorioTexto(detalles, "institucion", peticion.Institucion);
        AyudasValidacion.ObligatorioTexto(detalles, "tipo", peticion.Tipo);
        AyudasValidacion.NoEditableBooleano(detalles, "activo", peticion.Activo);
        AyudasValidacion.LanzarSiHayDetalles(detalles);

        int estudios = peticion.Estudios!.Value;
        await ValidarEstudioActivoAsync(estudios);

        var apoyo = new ApoyoProfesoral
        {
            Estudios = estudios,
            ConApoyo = peticion.ConApoyo!.Value,
            Institucion = peticion.Institucion!,
            Tipo = peticion.Tipo!,
            Activo = true
        };

        ResultadoCreacion<ApoyoProfesoral> resultado = await _repositorio.CrearAsync(apoyo);

        if (resultado.Estado == "existente")
        {
            throw new ConflictoExcepcion("Ya existe un apoyo profesoral activo para ese estudio.");
        }

        return resultado;
    }

    public async Task<ApoyoProfesoral> ReemplazarAsync(
        int estudios, ReemplazarApoyoProfesoralPeticion peticion)
    {
        var detalles = new List<DetalleValidacion>();

        AyudasValidacion.ObligatorioBooleano(detalles, "conApoyo", peticion.ConApoyo);
        AyudasValidacion.ObligatorioTexto(detalles, "institucion", peticion.Institucion);
        AyudasValidacion.ObligatorioTexto(detalles, "tipo", peticion.Tipo);
        AyudasValidacion.NoEditableBooleano(detalles, "activo", peticion.Activo);
        AyudasValidacion.ClaveCoincideConUrl(detalles, "estudios", peticion.Estudios, estudios);
        AyudasValidacion.LanzarSiHayDetalles(detalles);

        // 404 si el apoyo no existe o está retirado.
        _ = await ObtenerPorIdAsync(estudios);
        await ValidarEstudioActivoAsync(estudios);

        var apoyo = new ApoyoProfesoral
        {
            Estudios = estudios,
            ConApoyo = peticion.ConApoyo!.Value,
            Institucion = peticion.Institucion!,
            Tipo = peticion.Tipo!,
            Activo = true
        };

        int filas = await _repositorio.ReemplazarAsync(apoyo);
        if (filas == 0)
        {
            throw new NoEncontradoExcepcion("No existe un apoyo profesoral para ese estudio.");
        }

        return apoyo;
    }

    public async Task<ApoyoProfesoral> ActualizarParcialAsync(
        int estudios, ActualizarApoyoProfesoralParcialPeticion peticion)
    {
        var detalles = new List<DetalleValidacion>();
        var campos = new List<string>();

        AyudasValidacion.NoEditableBooleano(detalles, "activo", peticion.Activo);
        AyudasValidacion.ClaveCoincideConUrl(detalles, "estudios", peticion.Estudios, estudios);

        if (peticion.ConApoyo is not null)
        {
            campos.Add("conApoyo");
        }
        if (peticion.Institucion is not null)
        {
            AyudasValidacion.ObligatorioTexto(detalles, "institucion", peticion.Institucion);
            campos.Add("institucion");
        }
        if (peticion.Tipo is not null)
        {
            AyudasValidacion.ObligatorioTexto(detalles, "tipo", peticion.Tipo);
            campos.Add("tipo");
        }

        if (campos.Count == 0)
        {
            detalles.Add(new DetalleValidacion("cuerpo",
                "La petición no contiene campos para actualizar."));
        }

        AyudasValidacion.LanzarSiHayDetalles(detalles);

        ApoyoProfesoral existente = await ObtenerPorIdAsync(estudios);

        var actualizado = new ApoyoProfesoral
        {
            Estudios = existente.Estudios,
            ConApoyo = peticion.ConApoyo ?? existente.ConApoyo,
            Institucion = peticion.Institucion ?? existente.Institucion,
            Tipo = peticion.Tipo ?? existente.Tipo,
            Activo = existente.Activo
        };

        int filas = await _repositorio.ActualizarParcialAsync(actualizado, campos);
        if (filas == 0)
        {
            throw new NoEncontradoExcepcion("No existe un apoyo profesoral para ese estudio.");
        }

        return actualizado;
    }

    public async Task RetirarAsync(int estudios)
    {
        int filas = await _repositorio.RetirarAsync(estudios);

        if (filas == 0)
        {
            throw new NoEncontradoExcepcion("No existe un apoyo profesoral para ese estudio.");
        }
    }

    // El padre debe existir y estar activo: la FK sola no detecta un retirado.
    private async Task ValidarEstudioActivoAsync(int estudios)
    {
        if (!await _estudioRepositorio.ExisteActivoAsync(estudios))
        {
            throw new ConflictoExcepcion("El estudio no existe o está retirado.");
        }
    }
}
