using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;

namespace GestionProfesoral.Api.Servicios;

// Contrato de negocio de la tabla puente `estudio_ac`.
public interface IEstudioAcServicio
{
    Task<PagedResult<EstudioAc>> ListarAsync(string? limite);
    Task<EstudioAc> ObtenerPorClaveAsync(int estudio, string areaConocimiento);
    Task<EstudioAc> CrearAsync(CrearEstudioAcPeticion peticion);
    Task RetirarAsync(int estudio, string areaConocimiento);
}
