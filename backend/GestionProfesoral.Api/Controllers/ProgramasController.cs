using GestionProfesoral.Api.Atributos;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace GestionProfesoral.Api.Controllers;

// Endpoint ESPECÍFICO del recurso programas (metodología §6.1: nada de rutas
// genéricas /api/{tabla}). Este controlador solo habla con la interfaz del
// servicio: jamás toca SQL ni conoce Dapper (Artículo 3).
//
// Este archivo NO tiene try/catch: las excepciones de negocio suben solas hasta
// ManejadorErroresMiddleware, que las traduce a 422/404/409/500 con el sobre
// de errores del Artículo 9.
[ApiController]                     // activa la validación del body → 422 vía Program.cs
[Route("api/programas")]            // la ruta exacta que fija 6_contracts.md
[RequierePermiso("interfaz.programas")]
public class ProgramasController : ControllerBase
{
    // La capa de negocio, siempre como INTERFAZ (nunca la clase concreta).
    private readonly IServicioPrograma _servicio;

    public ProgramasController(IServicioPrograma servicio)
    {
        _servicio = servicio;       // llega por inyección de dependencias
    }

    // GET /api/programas?limite=20
    // 200 → {total, limite, datos}   ·   sin activos → 204 SIN cuerpo
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string? limite)
    {
        // `limite` llega como TEXTO a propósito: así el servicio responde 422
        // con los mensajes exactos del contrato para "abc", 0, -1 o 101 (C6).
        PagedResult<Programa> resultado = await _servicio.ListarAsync(limite);

        if (resultado.Datos.Count == 0)
        {
            return NoContent();     // 204: listado vacío no lleva cuerpo (quickstart)
        }

        return Ok(resultado);       // 200 con el sobre paginado
    }

    // GET /api/programas/{id} → 200 con el objeto · 404 si no existe/inactivo
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        // Si el servicio no lo encuentra lanza NoEncontradoExcepcion → 404
        // (traducido por el Middleware, no por este controlador).
        return Ok(await _servicio.ObtenerPorIdAsync(id));
    }

    // POST /api/programas → 201 Created con el objeto (incluye id y activo: true)
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearProgramaPeticion peticion)
    {
        Programa creado = await _servicio.CrearAsync(peticion);

        // 201 + cabecera Location apuntando al recurso recién nacido.
        return Created($"/api/programas/{creado.Id}", creado);
    }

    // PUT /api/programas/{id} → 200 con el objeto actualizado · 422 si falta
    // algún campo (reemplazo COMPLETO) · 404 si no existe/inactivo
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Reemplazar(int id, [FromBody] ReemplazarProgramaPeticion peticion)
    {
        return Ok(await _servicio.ReemplazarAsync(id, peticion));
    }

    // PATCH /api/programas/{id} → 200 con el objeto completo (solo cambió lo
    // enviado) · 422 · 404
    [HttpPatch("{id:int}")]
    public async Task<IActionResult> ActualizarParcial(int id, [FromBody] ActualizarProgramaParcialPeticion peticion)
    {
        return Ok(await _servicio.ActualizarParcialAsync(id, peticion));
    }

    // DELETE /api/programas/{id} → 204 No Content (borrado LÓGICO) · segunda
    // vez → 404
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Retirar(int id)
    {
        await _servicio.RetirarAsync(id);
        return NoContent();         // 204: retire bien, pero no hay cuerpo que devolver
    }
}
