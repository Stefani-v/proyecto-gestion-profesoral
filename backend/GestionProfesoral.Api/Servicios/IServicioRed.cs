using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;

namespace GestionProfesoral.Api.Servicios;

// Contrato de la capa de negocio de `red` (Historia 4).
// El controlador solo conoce ESTA interfaz: nunca la implementación.
//
// Las seis operaciones del CRUD, una por verbo (D-v1-12):
//   · ListarAsync             → GET    /api/redes
//   · ObtenerPorIdrAsync      → GET    /api/redes/{idr}
//   · CrearAsync              → POST   /api/redes
//   · ReemplazarAsync         → PUT    /api/redes/{idr}
//   · ActualizarParcialAsync  → PATCH  /api/redes/{idr}
//   · RetirarAsync            → DELETE /api/redes/{idr}
//
// El idr es INT IDENTITY (C2): lo asigna la base, no el cliente — sin 409.
// Su particularidad: `url` es OPCIONAL (Historia 4) — "url": null en el 201.
public interface IServicioRed
{
    // Listado paginado. `limiteEnTexto` llega crudo de la query string para
    // que SEA ESTA CAPA quien responda 422 con los mensajes exactos del
    // contrato ("El límite debe ser un número entero." / rango 1..100) — C6.
    Task<PagedResult<Red>> ListarAsync(string? limiteEnTexto);

    // Devuelve la red activa o lanza NoEncontradoExcepcion → 404.
    Task<Red> ObtenerPorIdrAsync(int idr);

    // Valida el body del POST (Historia 4) y crea el registro con el idr
    // que asignó la base. `url` opcional: null si no llegó (sin 409).
    Task<Red> CrearAsync(CrearRedPeticion peticion);

    // Reemplazo COMPLETO (Artículo 8): nombre y pais obligatorios; `url`
    // opcional — null/"" aquí VACÍA la url (semántica del PUT).
    Task<Red> ReemplazarAsync(int idr, ReemplazarRedPeticion peticion);

    // Corrección PARCIAL de nombre, url y/o pais (§5). `url` no se vacía
    // por PATCH: vaciar es trabajo del PUT.
    Task<Red> ActualizarParcialAsync(int idr, ActualizarRedParcialPeticion peticion);

    // Retiro LÓGICO (Artículo 4); segunda vez → 404.
    Task RetirarAsync(int idr);
}
