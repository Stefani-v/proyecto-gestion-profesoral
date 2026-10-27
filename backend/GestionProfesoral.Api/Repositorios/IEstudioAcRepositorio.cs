using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

// Contrato de persistencia de la tabla puente `estudio_ac`.
// Solo GET, POST y DELETE: no hay PUT/PATCH (la pareja no tiene atributos).
public interface IEstudioAcRepositorio
{
    Task<List<EstudioAc>> ObtenerTodosAsync(int limite, int? estudio = null);
    Task<int> ContarActivosAsync(int? estudio = null);
    Task<EstudioAc?> ObtenerPorClaveAsync(int estudio, string areaConocimiento);

    // ¿El estudio tiene al menos un área activa? Lo usa el 409 del DELETE
    // de estudios_realizados.
    Task<bool> ExisteActivoAsync(int estudio);

    // ¿El área existe y está activa? El SP de consulta filtra activo = 1.
    Task<bool> ExisteAreaActivaAsync(string areaConocimiento);

    // "nueva" o "existente" (la pareja ya estaba ocupada, activa o retirada).
    Task<ResultadoCreacion<EstudioAc>> CrearAsync(EstudioAc estudioAc);

    Task<int> RetirarAsync(int estudio, string areaConocimiento);
}
