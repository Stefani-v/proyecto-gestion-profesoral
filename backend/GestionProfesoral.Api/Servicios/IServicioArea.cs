using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;

namespace GestionProfesoral.Api.Servicios;

// Contrato de la capa de negocio de `area_conocimiento` (Historia 5).
// El controlador solo conoce ESTA interfaz: nunca la implementación.
//
// Las seis operaciones del CRUD, una por verbo, con la misma forma que
// IServicioPrograma (D-v1-12):
//   · ListarAsync            → GET    /api/areas-conocimiento
//   · ObtenerPorIdAsync      → GET    /api/areas-conocimiento/{id}
//   · CrearAsync             → POST   /api/areas-conocimiento
//   · ReemplazarAsync        → PUT    /api/areas-conocimiento/{id}
//   · ActualizarParcialAsync → PATCH  /api/areas-conocimiento/{id}
//   · RetirarAsync           → DELETE /api/areas-conocimiento/{id}
//
// La DIFERENCIA con `programa`: aquí el identificador es la clave NATURAL
// `id` (VARCHAR(6), C2), así que las firmas usan `string id`, y el POST
// puede toparse con un id ya ocupado → 409 (C3).
public interface IServicioArea
{
    // Listado paginado. `limiteEnTexto` llega crudo de la query string para que
    // SEA ESTA CAPA quien responda 422 con los mensajes exactos del contrato
    // ("El límite debe ser un número entero." / rango 1..100) — C6.
    Task<PagedResult<AreaConocimiento>> ListarAsync(string? limiteEnTexto);

    // Devuelve el área activa o lanza NoEncontradoExcepcion → 404.
    Task<AreaConocimiento> ObtenerPorIdAsync(string id);

    // Valida el body del POST (Historia 5) y crea el registro.
    // id natural ya ocupado (activo o retirado) → ConflictoExcepcion → 409.
    Task<AreaConocimiento> CrearAsync(CrearAreaPeticion peticion);

    // Reemplaza TODOS los campos (Artículo 8); el id del cuerpo debe coincidir
    // con el de la URL (si no → 422).
    Task<AreaConocimiento> ReemplazarAsync(string id, ReemplazarAreaPeticion peticion);

    // Corrige SOLO los campos enviados (Historia 2), conservando el resto.
    // El id NO es editable por PATCH.
    Task<AreaConocimiento> ActualizarParcialAsync(string id, ActualizarAreaParcialPeticion peticion);

    // Retirar = borrado LÓGICO (activo = 0), nunca un DELETE físico (Artículo 4).
    Task RetirarAsync(string id);
}