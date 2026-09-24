using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

// Contrato de persistencia de `area_conocimiento`. El SERVICIO solo conoce
// esta interfaz: no sabe si debajo hay SQL Server, Dapper o un archivo de
// texto (Artículo 3 — el servicio no conoce el motor).
//
// Un método por operación, exactamente los que lista el 3_plan.md, con el
// mismo diseño que IRepositorioPrograma (D-v1-12: la conexión + Dapper viven
// en métodos protegidos del repositorio concreto):
//
//   · ObtenerTodosAsync      → SELECT ... TOP (@limite) WHERE activo = 1
//   · ContarActivosAsync     → SELECT COUNT(*) WHERE activo = 1  (para el total global)
//   · ObtenerPorIdAsync      → SELECT WHERE id = @Id AND activo = 1
//   · ExisteAsync            → SELECT 1 WHERE id = @Id  (con o sin activo: detecta duplicados retirados)
//   · CrearAsync             → INSERT (devuelve filas: 0 = clave duplicada)
//   · ReemplazarAsync        → UPDATE de todas las columnas (PUT)
//   · ActualizarParcialAsync → UPDATE de las columnas enviadas (PATCH)
//   · RetirarAsync           → UPDATE activo = 0 (DELETE lógico)
//
// La DIFERENCIA con `programa`: su `id` es una clave NATURAL `VARCHAR(6)`
// (2_spec.md C2), no un IDENTITY. Por eso CrearAsync devuelve filas afectadas
// (el servicio detecta el duplicado con ExisteAsync → 409), y no hay
// SCOPE_IDENTITY().
public interface IRepositorioArea
{
    // Devuelve hasta `limite` áreas ACTIVAS, ordenadas por id para que la
    // página sea estable. Ordena y limita la BASE, no la memoria.
    Task<List<AreaConocimiento>> ObtenerTodosAsync(int limite);

    // Cantidad GLOBAL de activas, SIN aplicar el límite: es el "total" del
    // sobre {total, limite, datos} (C6 / D-v1-10).
    Task<int> ContarActivasAsync();

    // Devuelve null si no existe o si está retirada (activo = 0) — así el
    // servicio responde 404 sin tener que preguntar dos veces.
    Task<AreaConocimiento?> ObtenerPorIdAsync(string id);

    // ¿Existe el id en la tabla (aunque esté activo = 0)? Se usa SOLO para el
    // 409 de creación: un id natural retirado sigue ocupado (C3 / D-v1-11).
    Task<bool> ExisteAsync(string id);

    // Inserta la fila. Devuelve 0 si el id ya existe (PK) o 1 si insertó.
    Task<int> CrearAsync(AreaConocimiento area);

    // UPDATE con todas las columnas (PUT). Devuelve las filas afectadas:
    // 0 significa que no existía o estaba retirada → el servicio responde 404.
    Task<int> ReemplazarAsync(AreaConocimiento area);

    // UPDATE solo con las columnas listadas en `campos` (PATCH).
    // Devuelve las filas afectadas (0 → 404, por si otro hilo la retiró).
    Task<int> ActualizarParcialAsync(AreaConocimiento area, IReadOnlyCollection<string> campos);

    // UPDATE activo = 0 — el borrado LÓGICO (Artículo 4). Devuelve las filas
    // afectadas: un segundo intento sobre una ya retirada da 0 → 404.
    Task<int> RetirarAsync(string id);
}