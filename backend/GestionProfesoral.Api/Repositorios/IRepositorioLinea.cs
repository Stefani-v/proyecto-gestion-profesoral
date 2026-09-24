using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Repositorios;

// Contrato de persistencia de `linea_investigacion`. El SERVICIO solo conoce
// esta interfaz: no sabe si debajo hay SQL Server, Dapper o un archivo de
// texto (Artículo 3 — el servicio no conoce el motor).
//
// Un método por operación, con el mismo diseño que IRepositorioPrograma
// (D-v1-12: la conexión + Dapper viven en métodos protegidos del
// repositorio concreto):
//
//   · ObtenerTodosAsync      → SELECT ... TOP (@limite) WHERE activo = 1
//   · ContarActivosAsync     → SELECT COUNT(*) WHERE activo = 1  (para el total global)
//   · ObtenerPorIdAsync      → SELECT WHERE id = @id AND activo = 1
//   · CrearAsync             → INSERT + SCOPE_IDENTITY(): devuelve el id autogenerado
//   · ReemplazarAsync        → UPDATE de nombre y descripcion (PUT)
//   · ActualizarParcialAsync → UPDATE de descripcion (PATCH, criterio 3)
//   · RetirarAsync           → UPDATE activo = 0 (DELETE lógico)
//
// SIN ExisteAsync ni ningún soporte de 409: su clave es INT IDENTITY y la
// asigna la base (C2), así que el cliente no puede mandar un id duplicado.
// Tampoco impide nombres repetidos: el contrato no lo define como único.
public interface IRepositorioLinea
{
    // Devuelve hasta `limite` líneas ACTIVAS, ordenadas por id para que la
    // página sea estable. Ordena y limita la BASE, no la memoria.
    Task<List<LineaInvestigacion>> ObtenerTodosAsync(int limite);

    // Cantidad GLOBAL de activas, SIN aplicar el límite: es el "total" del
    // sobre {total, limite, datos} (C6). Puede ser 0: esta tabla no lleva siembra.
    Task<int> ContarActivosAsync();

    // La línea activa, o null si no existe / está retirada (→ 404).
    Task<LineaInvestigacion?> ObtenerPorIdAsync(int id);

    // INSERT de la fila nueva: devuelve el id que asignó el IDENTITY (C2).
    Task<int> CrearAsync(LineaInvestigacion linea);

    // UPDATE de nombre + descripcion; 0 filas = no existía/retirada → 404.
    Task<int> ReemplazarAsync(LineaInvestigacion linea);

    // UPDATE de solo las columnas que pidió el servicio (PATCH).
    Task<int> ActualizarParcialAsync(LineaInvestigacion linea, IReadOnlyCollection<string> campos);

    // Borrado LÓGICO (activo = 0); 0 filas = ya estaba retirada → 404.
    Task<int> RetirarAsync(int id);
}
