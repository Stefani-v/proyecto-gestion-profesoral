using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

// Contrato de persistencia de `estudios_realizados`. El servicio solo conoce
// esta interfaz: no sabe que debajo hay SQL Server ni Dapper (Artículo 3).
// Todos los métodos invocan procedimientos almacenados sp_*.
public interface IEstudioRealizadoRepositorio
{
    // Hasta `limite` estudios activos. `docente` opcional sirve al listado
    // anidado /api/docentes/{cedula}/estudios-realizados.
    Task<List<EstudioRealizado>> ObtenerTodosAsync(int limite, int? docente = null);

    // Total global de activos (con el mismo filtro opcional) para el sobre
    // {total, limite, datos}.
    Task<int> ContarActivosAsync(int? docente = null);

    // null si no existe o está retirado (activo = 0).
    Task<EstudioRealizado?> ObtenerPorIdAsync(int id);

    // Para el 409 del DELETE y para validar el padre en apoyo/beca/estudio_ac.
    Task<bool> ExisteActivoAsync(int id);

    // Inserta una fila y devuelve el id que asignó la base (IDENTITY).
    Task<int> CrearAsync(EstudioRealizado estudio);

    // Inserta varias filas en UNA sola transacción. Si una falla, no queda
    // ninguna (contrato de los endpoints anidados).
    Task<List<EstudioRealizado>> CrearLoteAsync(int docente, IReadOnlyList<EstudioRealizado> estudios);

    // UPDATE de todas las columnas (PUT). 0 filas → 404.
    Task<int> ReemplazarAsync(EstudioRealizado estudio);

    // UPDATE de las columnas enviadas (PATCH). El servicio ya fusionó el
    // objeto completo; el SP escribe todas las columnas de la fila.
    Task<int> ActualizarParcialAsync(EstudioRealizado estudio, IReadOnlyCollection<string> campos);

    // UPDATE activo = 0 (DELETE lógico). 0 filas → 404.
    Task<int> RetirarAsync(int id);
}
