using GestionProfesoral.Api.Atributos;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace GestionProfesoral.Api.Controllers;

// Endpoint ESPECÍFICO del recurso redes (metodología §6.1: nada de rutas
// genéricas /api/{tabla}). Solo habla con la interfaz del servicio: jamás
// toca SQL ni conoce Dapper (Artículo 3).
//
// Como en /api/programas y /api/lineas-investigacion, los {idr} llevan la
// restricción :int — el idr es INT IDENTITY (C2), así que un valor no
// numérico ni siquiera llega a la acción (la ruta no matchea → 404), en vez
// de producir un 400 con el ProblemDetails del framework que rompería el
// sobre del Artículo 9.
//
// Nota de nombres: la columna de la clave se llama `idr` (no `id`) y el
// contrato §5 usa /api/redes/{idr}; el parámetro sigue ese nombre exacto.
//
// Sin try/catch: las excepciones de negocio suben solas hasta
// ManejadorErroresMiddleware (422/404/500 con el sobre del Artículo 9).
[ApiController]                          // activa la validación del body → 422 vía Program.cs
[Route("api/redes")]                     // la ruta exacta que fija 6_contracts.md §5
[RequierePermiso("interfaz.redes")]
public class RedesController : ControllerBase
{
    // El servicio llega por inyección de dependencias como INTERFAZ: este
    // controlador no conoce la implementación (Artículo 3, una sola flecha ↓).
    private readonly IServicioRed _servicio;

    public RedesController(IServicioRed servicio)
    {
        _servicio = servicio;
    }

    // GET /api/redes?limite=20
    // → 200 con el sobre {total, limite, datos} · sin activas → 204 SIN cuerpo
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string? limite)
    {
        // `limite` llega como TEXTO a propósito: así el servicio responde 422
        // con los mensajes exactos del contrato para "abc", 0, -1 o 101 (C6).
        PagedResult<Red> resultado = await _servicio.ListarAsync(limite);

        if (resultado.Datos.Count == 0)
        {
            return NoContent();     // 204: listado vacío no lleva cuerpo (quickstart)
        }

        return Ok(resultado);       // 200 con el sobre paginado
    }

    // GET /api/redes/{idr} → 200 con el objeto · 404 si no existe/inactiva
    [HttpGet("{idr:int}")]
    public async Task<IActionResult> ObtenerPorIdr(int idr)
    {
        // Si el servicio no la encuentra lanza NoEncontradoExcepcion → 404
        // (traducido por el Middleware, no por este controlador).
        return Ok(await _servicio.ObtenerPorIdrAsync(idr));
    }

    // POST /api/redes → 201 Created con el objeto (incluye el idr que asignó
    // la base y activo: true) · 422 si falta nombre o pais. `url` es
    // OPCIONAL (Historia 4 / §5): si no llegó, el 201 trae "url": null,
    // jamás 422. (Sin 409: el idr no lo elige el cliente — IDENTITY / C2.)
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearRedPeticion peticion)
    {
        Red creada = await _servicio.CrearAsync(peticion);

        // 201 + cabecera Location apuntando al recurso recién nacido (idr numérico).
        return Created($"/api/redes/{creada.Idr}", creada);
    }

    // PUT /api/redes/{idr} → 200 con el objeto actualizado · 422 si falta
    // nombre o pais (la `url` sigue siendo opcional: null/"" la vacía — la
    // semántica del PUT es reemplazar) · 404 si no existe/inactiva. El body
    // va SIN idr (vive en la URL): no hay chequeo de coincidencia como en áreas.
    [HttpPut("{idr:int}")]
    public async Task<IActionResult> Reemplazar(int idr, [FromBody] ReemplazarRedPeticion peticion)
    {
        return Ok(await _servicio.ReemplazarAsync(idr, peticion));
    }

    // PATCH /api/redes/{idr} → 200 con el objeto completo (solo cambiaron
    // los campos enviados: cualquier subconjunto de nombre/url/pais) · 422
    // si nombre/pais llegaron vacíos · 404. `url` NO se vacía por PATCH
    // (doctrina de fechaCierre: vaciar es semántica del PUT).
    [HttpPatch("{idr:int}")]
    public async Task<IActionResult> ActualizarParcial(int idr, [FromBody] ActualizarRedParcialPeticion peticion)
    {
        return Ok(await _servicio.ActualizarParcialAsync(idr, peticion));
    }

    // DELETE /api/redes/{idr} → 204 SIN cuerpo · segunda vez → 404
    // (borrado LÓGICO: la fila queda con activo = 0)
    [HttpDelete("{idr:int}")]
    public async Task<IActionResult> Retirar(int idr)
    {
        // El servicio lanza NoEncontradoExcepcion → 404 si no había fila viva.
        await _servicio.RetirarAsync(idr);
        return NoContent();
    }
}
