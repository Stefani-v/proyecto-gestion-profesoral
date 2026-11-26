using GestionProfesoral.Api.Atributos;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace GestionProfesoral.Api.Controllers;

// Endpoint ESPECÍFICO del recurso areas de conocimiento (metodología §6.1:
// nada de rutas genéricas /api/{tabla}). Este controlador solo habla con la
// interfaz del servicio: jamás toca SQL ni conoce Dapper (Artículo 3).
//
// A diferencia de ProgramasController, aquí el id es la clave NATURAL
// `VARCHAR(6)` del catálogo ('1A01', '5C01', …), así que las rutas usan
// {id} sin constraint de int.
//
// Este archivo NO tiene try/catch: las excepciones de negocio suben solas hasta
// ManejadorErroresMiddleware, que las traduce a 422/404/409/500 con el sobre
// de errores del Artículo 9.
[ApiController]                     // activa la validación del body → 422 vía Program.cs
[Route("api/areas-conocimiento")]   // la ruta exacta que fija 6_contracts.md
[RequierePermiso("interfaz.areas-conocimiento")]
public class AreasController : ControllerBase
{
    // La capa de negocio, siempre como INTERFAZ (nunca la clase concreta).
    private readonly IServicioArea _servicio;

    public AreasController(IServicioArea servicio)
    {
        _servicio = servicio;       // llega por inyección de dependencias
    }

    // GET /api/areas-conocimiento?limite=20
    // 200 → {total, limite, datos}   ·   sin activas → 204 SIN cuerpo
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string? limite)
    {
        // `limite` llega como TEXTO a propósito: así el servicio responde 422
        // con los mensajes exactos del contrato para "abc", 0, -1 o 101 (C6).
        PagedResult<AreaConocimiento> resultado = await _servicio.ListarAsync(limite);

        if (resultado.Datos.Count == 0)
        {
            return NoContent();     // 204: listado vacío no lleva cuerpo (quickstart)
        }

        return Ok(resultado);       // 200 con el sobre paginado
    }

    // GET /api/areas-conocimiento/{id} → 200 con el objeto · 404 si no existe/inactiva
    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerPorId(string id)
    {
        // Si el servicio no la encuentra lanza NoEncontradoExcepcion → 404
        // (traducido por el Middleware, no por este controlador).
        return Ok(await _servicio.ObtenerPorIdAsync(id));
    }

    // POST /api/areas-conocimiento → 201 Created con el objeto (incluye id y activo: true)
    // · 409 si el id natural ya existe (activo o retirado) · 422 si falta algún campo
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearAreaPeticion peticion)
    {
        AreaConocimiento creada = await _servicio.CrearAsync(peticion);

        // 201 + cabecera Location apuntando al recurso recién nacido.
        return Created($"/api/areas-conocimiento/{creada.Id}", creada);
    }

    // PUT /api/areas-conocimiento/{id} → 200 con el objeto actualizado · 422 si
    // falta algún campo o el id del cuerpo no coincide · 404 si no existe/inactiva
    [HttpPut("{id}")]
    public async Task<IActionResult> Reemplazar(string id, [FromBody] ReemplazarAreaPeticion peticion)
    {
        return Ok(await _servicio.ReemplazarAsync(id, peticion));
    }

    // PATCH /api/areas-conocimiento/{id} → 200 con el objeto completo (solo cambió
    // lo enviado; el id NO es editable) · 422 · 404
    [HttpPatch("{id}")]
    public async Task<IActionResult> ActualizarParcial(string id, [FromBody] ActualizarAreaParcialPeticion peticion)
    {
        return Ok(await _servicio.ActualizarParcialAsync(id, peticion));
    }

    // DELETE /api/areas-conocimiento/{id} → 204 No Content (borrado LÓGICO) ·
    // segunda vez → 404
    [HttpDelete("{id}")]
    public async Task<IActionResult> Retirar(string id)
    {
        await _servicio.RetirarAsync(id);
        return NoContent();         // 204: retire bien, pero no hay cuerpo que devolver
    }
}
