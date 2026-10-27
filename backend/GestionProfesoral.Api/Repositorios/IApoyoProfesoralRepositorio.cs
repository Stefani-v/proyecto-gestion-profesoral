using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

// Contrato de persistencia de `apoyo_profesoral` (uno a uno con estudios).
public interface IApoyoProfesoralRepositorio
{
    Task<List<ApoyoProfesoral>> ObtenerTodosAsync(int limite);
    Task<int> ContarActivosAsync();
    Task<ApoyoProfesoral?> ObtenerPorIdAsync(int estudios);

    // Para el 409 del DELETE del estudio padre.
    Task<bool> ExisteActivoAsync(int estudios);

    // El SP decide si la fila es nueva, reactivada o ya activa.
    Task<ResultadoCreacion<ApoyoProfesoral>> CrearAsync(ApoyoProfesoral apoyo);

    // UPDATE de todas las columnas (PUT). 0 filas → 404.
    Task<int> ReemplazarAsync(ApoyoProfesoral apoyo);

    // PATCH: el servicio fusiona y el SP escribe la fila completa.
    Task<int> ActualizarParcialAsync(ApoyoProfesoral apoyo, IReadOnlyCollection<string> campos);

    // UPDATE activo = 0. 0 filas → 404.
    Task<int> RetirarAsync(int estudios);
}
