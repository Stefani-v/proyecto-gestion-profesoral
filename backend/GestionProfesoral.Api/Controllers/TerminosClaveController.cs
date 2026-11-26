using GestionProfesoral.Api.Atributos;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace GestionProfesoral.Api.Controllers;

// Endpoint ESPECÍFICO del recurso terminos clave (metodología §6.1: nada de
// rutas genéricas /api/{tabla}). Solo habla con la interfaz del servicio:
// jamás toca SQL ni conoce Dapper (Artículo 3).
//
// La diferencia con los recursos anteriores: el {termino} de la ruta es texto
// libre CON ESPACIOS ("machine learning"), así que llega CODIFICADO en la URL
// (%20) y el framework lo entrega ya decodificado a los métodos.
//
// Sin try/catch: las excepciones de negocio suben solas hasta
// ManejadorErroresMiddleware (422/404/409/500 con el sobre del Artículo 9).
[ApiController]                     // activa la validación del body → 422 vía Program.cs
[Route("api/terminos-clave")]       // la ruta exacta que fija 6_contracts.md §2
[RequierePermiso("interfaz.terminos-clave")]
public class TerminosClaveController : ControllerBase
{
    // El servicio llega por inyección de dependencias como INTERFAZ: este
    // controlador no conoce la implementación (Artículo 3, una sola flecha ↓).
    private readonly IServicioTermino _servicio;

    public TerminosClaveController(IServicioTermino servicio)
    {
        _servicio = servicio;
    }

    // GET /api/terminos-clave?limite=20
    // → 200 con el sobre {total, limite, datos} · sin activos → 204 SIN cuerpo
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string? limite)
    {
        // `limite` llega como TEXTO a propósito: así el servicio responde 422
        // con los mensajes exactos del contrato para "abc", 0, -1 o 101 (C6).
        PagedResult<TerminoClave> resultado = await _servicio.ListarAsync(limite);

        if (resultado.Datos.Count == 0)
        {
            return NoContent();     // 204: listado vacío no lleva cuerpo (quickstart)
        }

        return Ok(resultado);       // 200 con el sobre paginado
    }

    // GET /api/terminos-clave/{termino} → 200 con el objeto · 404 si no existe/inactivo
    [HttpGet("{termino}")]
    public async Task<IActionResult> ObtenerPorTermino(string termino)
    {
        // Si el servicio no lo encuentra lanza NoEncontradoExcepcion → 404
        // (traducido por el Middleware, no por este controlador).
        return Ok(await _servicio.ObtenerPorTerminoAsync(termino));
    }

    // POST /api/terminos-clave → 201 Created con el objeto (incluye termino
    // y activo: true) · 409 si el término ya existe (activo o retirado) ·
    // 422 si falta termino o terminoIngles
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearTerminoPeticion peticion)
    {
        TerminoClave creado = await _servicio.CrearAsync(peticion);

        // 201 + cabecera Location apuntando al recurso recién nacido, con el
        // término CODIFICADO (trae espacios: "machine learning" → %20).
        // Uri.EscapeDataString hace seguro cualquier carácter del texto libre.
        return Created($"/api/terminos-clave/{Uri.EscapeDataString(creado.Termino)}", creado);
    }

    // PUT /api/terminos-clave/{termino} → 200 con el objeto actualizado ·
    // 422 si falta algún campo o el termino del cuerpo no coincide con la
    // URL · 404 si no existe/inactivo. (Nunca 409: la clave no se renombra.)
    [HttpPut("{termino}")]
    public async Task<IActionResult> Reemplazar(string termino, [FromBody] ReemplazarTerminoPeticion peticion)
    {
        return Ok(await _servicio.ReemplazarAsync(termino, peticion));
    }

    // PATCH /api/terminos-clave/{termino} → 200 con el objeto completo (solo
    // cambió terminoIngles; la clave NO es editable) · 422 · 404
    [HttpPatch("{termino}")]
    public async Task<IActionResult> ActualizarParcial(string termino, [FromBody] ActualizarTerminoParcialPeticion peticion)
    {
        return Ok(await _servicio.ActualizarParcialAsync(termino, peticion));
    }

    // DELETE /api/terminos-clave/{termino} → 204 SIN cuerpo · segunda vez →
    // 404 (borrado LÓGICO: la fila queda con activo = 0 y su clave ocupada)
    [HttpDelete("{termino}")]
    public async Task<IActionResult> Retirar(string termino)
    {
        // El servicio lanza NoEncontradoExcepcion → 404 si no había fila viva.
        await _servicio.RetirarAsync(termino);
        return NoContent();
    }
}
