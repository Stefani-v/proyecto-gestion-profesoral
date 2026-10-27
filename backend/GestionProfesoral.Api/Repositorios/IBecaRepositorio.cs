using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

// Contrato de persistencia de `beca` (uno a uno con estudios).
public interface IBecaRepositorio
{
    Task<List<Beca>> ObtenerTodosAsync(int limite);
    Task<int> ContarActivosAsync();
    Task<Beca?> ObtenerPorIdAsync(int estudios);

    // Para el 409 del DELETE del estudio padre.
    Task<bool> ExisteActivoAsync(int estudios);

    // El SP decide si la fila es nueva, reactivada o ya activa.
    Task<ResultadoCreacion<Beca>> CrearAsync(Beca beca);

    Task<int> ReemplazarAsync(Beca beca);
    Task<int> ActualizarParcialAsync(Beca beca, IReadOnlyCollection<string> campos);
    Task<int> RetirarAsync(int estudios);
}
