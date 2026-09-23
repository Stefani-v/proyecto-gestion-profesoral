using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

// Contrato de persistencia de `programa`. El SERVICIO solo conoce esta
// interfaz: no sabe si debajo hay SQL Server, Dapper o un archivo de texto
// (Artículo 3 — el servicio no conoce el motor).
//
// Un método por operación, exactamente los que lista el 3_plan.md:
//
//   · ObtenerTodosAsync      → SELECT ... TOP (@limite) WHERE activo = 1
//   · ContarActivosAsync     → SELECT COUNT(*) WHERE activo = 1  (para el total global)
//   · ObtenerPorIdAsync      → SELECT WHERE id = @Id AND activo = 1
//   · CrearAsync             → INSERT + SELECT SCOPE_IDENTITY()
//   · ReemplazarAsync        → UPDATE de todas las columnas (PUT)
//   · ActualizarParcialAsync → UPDATE de las columnas enviadas (PATCH)
//   · RetirarAsync           → UPDATE activo = 0 (DELETE lógico)
//
// NINGÚN método concatena datos del cliente en el SQL: siempre @parametro
// (Historia 9, criterio 4 — cero concatenación).
public interface IRepositorioPrograma
{
    // Devuelve hasta `limite` programas ACTIVOS, ordenados por id para que la
    // página sea estable. Ordena y limita la BASE, no la memoria.
    Task<List<Programa>> ObtenerTodosAsync(int limite);

    // Cantidad GLOBAL de activos, SIN aplicar el límite: es el "total" del
    // sobre {total, limite, datos} (C6 / D-v1-10).
    Task<int> ContarActivosAsync();

    // Devuelve null si no existe o si está retirado (activo = 0) — así el
    // servicio responde 404 sin tener que preguntar dos veces.
    Task<Programa?> ObtenerPorIdAsync(int id);

    // Inserta la fila y devuelve el id que asignó el sistema (IDENTITY / C2).
    Task<int> CrearAsync(Programa programa);

    // UPDATE con todas las columnas (PUT). Devuelve las filas afectadas:
    // 0 significa que no existía o estaba retirado → el servicio responde 404.
    Task<int> ReemplazarAsync(Programa programa);

    // UPDATE solo con las columnas listadas en `campos` (PATCH).
    // Devuelve las filas afectadas (0 → 404, por si otro hilo lo retiró).
    Task<int> ActualizarParcialAsync(Programa programa, IReadOnlyCollection<string> campos);

    // UPDATE activo = 0 — el borrado LÓGICO (Artículo 4). Devuelve las filas
    // afectadas: un segundo intento sobre un ya retirado da 0 → 404.
    Task<int> RetirarAsync(int id);
}
