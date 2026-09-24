using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;

namespace GestionProfesoral.Api.Servicios;

// Contrato de la capa de negocio de `linea_investigacion` (Historia 7).
// El controlador solo conoce ESTA interfaz: nunca la implementación.
//
// Las seis operaciones del CRUD, una por verbo (D-v1-12):
//   · ListarAsync             → GET    /api/lineas-investigacion
//   · ObtenerPorIdAsync       → GET    /api/lineas-investigacion/{id}
//   · CrearAsync              → POST   /api/lineas-investigacion
//   · ReemplazarAsync         → PUT    /api/lineas-investigacion/{id}
//   · ActualizarParcialAsync  → PATCH  /api/lineas-investigacion/{id}
//   · RetirarAsync            → DELETE /api/lineas-investigacion/{id}
//
// Los ids de las firmas son `int`: a diferencia de áreas/términos (clave
// natural que decide el cliente), aquí el id lo asigna la base (IDENTITY,
// C2) y viaja como número en la ruta.
public interface IServicioLinea
{
    // Listado paginado. `limiteEnTexto` llega crudo de la query string para
    // que SEA ESTA CAPA quien responda 422 con los mensajes exactos del
    // contrato ("El límite debe ser un número entero." / rango 1..100) — C6.
    Task<PagedResult<LineaInvestigacion>> ListarAsync(string? limiteEnTexto);

    // Devuelve la línea activa o lanza NoEncontradoExcepcion → 404.
    Task<LineaInvestigacion> ObtenerPorIdAsync(int id);

    // Valida el body del POST (Historia 7) y crea el registro con el id que
    // asignó la base. Sin 409: el identificador no lo elige el cliente.
    Task<LineaInvestigacion> CrearAsync(CrearLineaPeticion peticion);

    // Reemplazo COMPLETO (Artículo 8): nombre y descripcion obligatorios.
    Task<LineaInvestigacion> ReemplazarAsync(int id, ReemplazarLineaPeticion peticion);

    // Corrección PARCIAL de descripcion — el ÚNICO campo editable aquí
    // (Historia 7, criterio 3).
    Task<LineaInvestigacion> ActualizarParcialAsync(int id, ActualizarLineaParcialPeticion peticion);

    // Retiro LÓGICO (Artículo 4); segunda vez → 404.
    Task RetirarAsync(int id);
}
