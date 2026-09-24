using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;

namespace GestionProfesoral.Api.Servicios;

// Contrato de la capa de negocio de `termino_clave` (Historia 6).
// El controlador solo conoce ESTA interfaz: nunca la implementación.
//
// Las seis operaciones del CRUD, una por verbo, con la misma forma que
// IServicioArea (D-v1-12):
//   · ListarAsync             → GET    /api/terminos-clave
//   · ObtenerPorTerminoAsync  → GET    /api/terminos-clave/{termino}
//   · CrearAsync              → POST   /api/terminos-clave
//   · ReemplazarAsync         → PUT    /api/terminos-clave/{termino}
//   · ActualizarParcialAsync  → PATCH  /api/terminos-clave/{termino}
//   · RetirarAsync            → DELETE /api/terminos-clave/{termino}
//
// La clave es el PROPIO termino (texto libre con espacios): las firmas usan
// `string termino` (la URL llega ya decodificada) y el POST puede toparse
// con un término ya usado → 409 (C3).
public interface IServicioTermino
{
    // Listado paginado. `limiteEnTexto` llega crudo de la query string para
    // que SEA ESTA CAPA quien responda 422 con los mensajes exactos del
    // contrato ("El límite debe ser un número entero." / rango 1..100) — C6.
    Task<PagedResult<TerminoClave>> ListarAsync(string? limiteEnTexto);

    // Devuelve el término activo o lanza NoEncontradoExcepcion → 404.
    Task<TerminoClave> ObtenerPorTerminoAsync(string termino);

    // Valida el body del POST (Historia 6) y crea el registro.
    // Término ya ocupado (activo o retirado) → ConflictoExcepcion → 409.
    Task<TerminoClave> CrearAsync(CrearTerminoPeticion peticion);

    // Reemplazo COMPLETO (Artículo 8): el termino del cuerpo debe coincidir
    // con la URL (si difiere → 422); solo terminoIngles se actualiza.
    Task<TerminoClave> ReemplazarAsync(string termino, ReemplazarTerminoPeticion peticion);

    // Corrección PARCIAL de terminoIngles (Historia 2 / §2).
    Task<TerminoClave> ActualizarParcialAsync(string termino, ActualizarTerminoParcialPeticion peticion);

    // Retiro LÓGICO (Historia 3 / Artículo 4); segunda vez → 404.
    Task RetirarAsync(string termino);
}
