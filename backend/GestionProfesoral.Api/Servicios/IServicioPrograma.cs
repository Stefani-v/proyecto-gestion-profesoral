using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;

namespace GestionProfesoral.Api.Servicios;

// Contrato de la capa de negocio de `programa` (Historias 1, 2 y 3).
// El controlador solo conoce ESTA interfaz: nunca la implementación.
//
// Las seis operaciones del CRUD, una por verbo:
//   · ListarAsync            → GET    /api/programas
//   · ObtenerPorIdAsync      → GET    /api/programas/{id}
//   · CrearAsync             → POST   /api/programas
//   · ReemplazarAsync        → PUT    /api/programas/{id}
//   · ActualizarParcialAsync → PATCH  /api/programas/{id}
//   · RetirarAsync           → DELETE /api/programas/{id}
//
// Ninguna de estas firmas menciona HTTP ni SQL: esta capa no sabe de ninguna
// de las dos cosas (Artículo 3 de la constitución).
public interface IServicioPrograma
{
    // Listado paginado. `limiteEnTexto` llega crudo de la query string para que
    // SEA ESTA CAPA quien responda 422 con los mensajes exactos del contrato
    // ("El límite debe ser un número entero." / rango 1..100) — C6.
    Task<PagedResult<Programa>> ListarAsync(string? limiteEnTexto);

    // Devuelve el programa activo o lanza NoEncontradoExcepcion → 404.
    Task<Programa> ObtenerPorIdAsync(int id);

    // Valida el body del POST (Historia 1) y crea el registro.
    // Si algo no cumple la spec lanza ValidacionExcepcion → 422.
    Task<Programa> CrearAsync(CrearProgramaPeticion peticion);

    // Reemplaza TODOS los campos (Artículo 8): lo que no se declare → 422.
    Task<Programa> ReemplazarAsync(int id, ReemplazarProgramaPeticion peticion);

    // Corrige SOLO los campos enviados (Historia 2), conservando el resto.
    Task<Programa> ActualizarParcialAsync(int id, ActualizarProgramaParcialPeticion peticion);

    // Retirar = borrado LÓGICO (activo = 0), nunca un DELETE físico (Artículo 4).
    Task RetirarAsync(int id);
}
