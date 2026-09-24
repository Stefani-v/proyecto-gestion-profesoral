using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

// Contrato de persistencia de `termino_clave`. El SERVICIO solo conoce
// esta interfaz: no sabe si debajo hay SQL Server, Dapper o un archivo de
// texto (Artículo 3 — el servicio no conoce el motor).
//
// Un método por operación, con el mismo diseño que IRepositorioArea
// (D-v1-12: la conexión + Dapper viven en métodos protegidos del
// repositorio concreto):
//
//   · ObtenerTodosAsync       → SELECT ... TOP (@limite) WHERE activo = 1
//   · ContarActivasAsync      → SELECT COUNT(*) WHERE activo = 1  (para el total global)
//   · ObtenerPorTerminoAsync  → SELECT WHERE termino = @termino AND activo = 1
//   · ExisteAsync             → SELECT 1 WHERE termino = @termino  (con o sin activo: detecta duplicados retirados)
//   · CrearAsync              → INSERT (devuelve filas afectadas)
//   · ReemplazarAsync         → UPDATE del único campo editable (PUT)
//   · ActualizarParcialAsync  → UPDATE de las columnas enviadas (PATCH)
//   · RetirarAsync            → UPDATE activo = 0 (DELETE lógico)
//
// Como `area_conocimiento`, su clave es NATURAL — pero aquí es texto libre
// NVARCHAR(150) (no un código de 6 del catálogo): el servicio la trae de la
// URL ya decodificada y la persiste tal cual, siempre parametrizada.
public interface IRepositorioTermino
{
    // Devuelve hasta `limite` términos ACTIVOS, ordenados por termino para
    // que la página sea estable. Ordena y limita la BASE, no la memoria.
    Task<List<TerminoClave>> ObtenerTodosAsync(int limite);

    // Cantidad GLOBAL de activos, SIN aplicar el límite: es el "total" del
    // sobre {total, limite, datos} (C6). Puede ser 0: esta tabla no lleva siembra.
    Task<int> ContarActivasAsync();

    // El término activo, o null si no existe / está retirado (→ 404).
    Task<TerminoClave?> ObtenerPorTerminoAsync(string termino);

    // ¿La clave ya está ocupada, activa o retirada? Soporte del 409 (C3 / D-v1-11).
    Task<bool> ExisteAsync(string termino);

    // INSERT con la clave natural que decidió quien registra: filas afectadas.
    Task<int> CrearAsync(TerminoClave termino);

    // UPDATE del único campo editable; 0 filas = no existía/retirado → 404.
    Task<int> ReemplazarAsync(TerminoClave termino);

    // UPDATE de solo las columnas que pidió el servicio (PATCH).
    Task<int> ActualizarParcialAsync(TerminoClave termino, IReadOnlyCollection<string> campos);

    // Borrado LÓGICO (activo = 0); 0 filas = ya estaba retirado → 404.
    Task<int> RetirarAsync(string termino);
}
