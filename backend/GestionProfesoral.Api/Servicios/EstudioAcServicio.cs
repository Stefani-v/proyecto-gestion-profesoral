using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Servicios;

// Reglas de negocio de `estudio_ac`: tabla puente SIN atributos.
// Solo GET, POST y DELETE; el 405 de PUT/PATCH lo resuelve el routing.
public class EstudioAcServicio : IEstudioAcServicio
{
    private readonly IEstudioAcRepositorio _repositorio;
    private readonly IEstudioRealizadoRepositorio _estudioRepositorio;

    public EstudioAcServicio(
        IEstudioAcRepositorio repositorio,
        IEstudioRealizadoRepositorio estudioRepositorio)
    {
        _repositorio = repositorio;
        _estudioRepositorio = estudioRepositorio;
    }

    public async Task<PagedResult<EstudioAc>> ListarAsync(string? limite)
    {
        int limiteValidado = AyudasValidacion.Limite(limite);
        int total = await _repositorio.ContarActivosAsync();
        List<EstudioAc> datos = await _repositorio.ObtenerTodosAsync(limiteValidado);

        return new PagedResult<EstudioAc>
        {
            Total = total,
            Limite = limiteValidado,
            Datos = datos
        };
    }

    public async Task<EstudioAc> ObtenerPorClaveAsync(int estudio, string areaConocimiento)
    {
        EstudioAc? fila = await _repositorio.ObtenerPorClaveAsync(estudio, areaConocimiento);

        if (fila is null)
        {
            throw new NoEncontradoExcepcion(
                "No existe una relación entre ese estudio y esa área de conocimiento.");
        }

        return fila;
    }

    public async Task<EstudioAc> CrearAsync(CrearEstudioAcPeticion peticion)
    {
        var detalles = new List<DetalleValidacion>();

        AyudasValidacion.ObligatorioEntero(detalles, "estudio", peticion.Estudio);
        AyudasValidacion.ObligatorioTexto(detalles, "areaConocimiento", peticion.AreaConocimiento);
        AyudasValidacion.NoEditableBooleano(detalles, "activo", peticion.Activo);
        AyudasValidacion.LanzarSiHayDetalles(detalles);

        int estudio = peticion.Estudio!.Value;
        string area = peticion.AreaConocimiento!;

        // El padre debe existir y estar activo (la FK sola no detecta retirados).
        if (!await _estudioRepositorio.ExisteActivoAsync(estudio))
        {
            throw new ConflictoExcepcion("El estudio no existe o está retirado.");
        }

        if (!await _repositorio.ExisteAreaActivaAsync(area))
        {
            throw new ConflictoExcepcion("El área de conocimiento no existe o está retirada.");
        }

        var fila = new EstudioAc
        {
            Estudio = estudio,
            AreaConocimiento = area,
            Activo = true
        };

        ResultadoCreacion<EstudioAc> resultado = await _repositorio.CrearAsync(fila);

        if (resultado.Estado == "existente")
        {
            throw new ConflictoExcepcion(
                "Ya existe la relación entre ese estudio y esa área de conocimiento.");
        }

        return resultado.Fila!;
    }

    public async Task RetirarAsync(int estudio, string areaConocimiento)
    {
        int filas = await _repositorio.RetirarAsync(estudio, areaConocimiento);

        if (filas == 0)
        {
            throw new NoEncontradoExcepcion(
                "No existe una relación entre ese estudio y esa área de conocimiento.");
        }
    }
}
