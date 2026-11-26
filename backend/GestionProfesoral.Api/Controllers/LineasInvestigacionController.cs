using GestionProfesoral.Api.Atributos;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace GestionProfesoral.Api.Controllers;

// Endpoint ESPECÍFICO del recurso líneas de investigación (metodología §6.1:
// nada de rutas genéricas /api/{tabla}). Solo habla con la interfaz del
// servicio: jamás toca SQL ni conoce Dapper (Artículo 3).
//
// Como en /api/programas, los {id} llevan la restricción :int — el id es
// INT IDENTITY (C2), así que un valor no numérico ni siquiera llega a la
// acción (la ruta no matchea → 404), en vez de producir un 400 con el
// ProblemDetails del framework que rompería el sobre del Artículo 9.
//
// Sin try/catch: las excepciones de negocio suben solas hasta
// ManejadorErroresMiddleware (422/404/500 con el sobre del Artículo 9).
[ApiController]                          // activa la validación del body → 422 vía Program.cs
[Route("api/lineas-investigacion")]      // la ruta exacta que fija 6_contracts.md §3
[RequierePermiso("interfaz.lineas-investigacion")]
public class LineasInvestigacionController : ControllerBase
{
    // El servicio llega por inyección de dependencias como INTERFAZ: este
    // controlador no conoce la implementación (Artículo 3, una sola flecha ↓).
    private readonly IServicioLinea _servicio;

    public LineasInvestigacionController(IServicioLinea servicio)
    {
        _servicio = servicio;
    }

    // GET /api/lineas-investigacion?limite=20
    // → 200 con el sobre {total, limite, datos} · sin activas → 204 SIN cuerpo
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string? limite)
    {
        // `limite` llega como TEXTO a propósito: así el servicio responde 422
        // con los mensajes exactos del contrato para "abc", 0, -1 o 101 (C6).
        PagedResult<LineaInvestigacion> resultado = await _servicio.ListarAsync(limite);

        if (resultado.Datos.Count == 0)
        {
            return NoContent();     // 204: listado vacío no lleva cuerpo (quickstart)
        }

        return Ok(resultado);       // 200 con el sobre paginado
    }

    // GET /api/lineas-investigacion/{id} → 200 con el objeto · 404 si no existe/inactiva
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        // Si el servicio no la encuentra lanza NoEncontradoExcepcion → 404
        // (traducido por el Middleware, no por este controlador).
        return Ok(await _servicio.ObtenerPorIdAsync(id));
    }

    // POST /api/lineas-investigacion → 201 Created con el objeto (incluye el
    // id que asignó la base y activo: true) · 422 si falta nombre o descripcion.
    // (Sin 409: el id no lo elige el cliente — IDENTITY / C2.)
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearLineaPeticion peticion)
    {
        LineaInvestigacion creada = await _servicio.CrearAsync(peticion);

        // 201 + cabecera Location apuntando al recurso recién nacido (id numérico).
        return Created($"/api/lineas-investigacion/{creada.Id}", creada);
    }

    // PUT /api/lineas-investigacion/{id} → 200 con el objeto actualizado ·
    // 422 si falta algún campo · 404 si no existe/inactiva. El body va SIN
    // id (vive en la URL): no hay chequeo de coincidencia como en áreas.
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Reemplazar(int id, [FromBody] ReemplazarLineaPeticion peticion)
    {
        return Ok(await _servicio.ReemplazarAsync(id, peticion));
    }

    // PATCH /api/lineas-investigacion/{id} → 200 con el objeto completo (solo
    // cambió descripcion — Historia 7, criterio 3; el nombre es intocable
    // aquí) · 422 · 404
    [HttpPatch("{id:int}")]
    public async Task<IActionResult> ActualizarParcial(int id, [FromBody] ActualizarLineaParcialPeticion peticion)
    {
        return Ok(await _servicio.ActualizarParcialAsync(id, peticion));
    }

    // DELETE /api/lineas-investigacion/{id} → 204 SIN cuerpo · segunda vez →
    // 404 (borrado LÓGICO: la fila queda con activo = 0)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Retirar(int id)
    {
        // El servicio lanza NoEncontradoExcepcion → 404 si no había fila viva.
        await _servicio.RetirarAsync(id);
        return NoContent();
    }
}
