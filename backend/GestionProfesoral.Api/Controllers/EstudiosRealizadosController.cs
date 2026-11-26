using GestionProfesoral.Api.Atributos;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace GestionProfesoral.Api.Controllers;

// Endpoints del recurso `estudios_realizados`. El controlador solo habla con
// la interfaz del servicio; las excepciones de negocio las traduce el
// ManejadorErroresMiddleware (404/409/422/500).
[ApiController]
[Route("api/estudios-realizados")]
[RequierePermiso("interfaz.estudios-realizados")]
public class EstudiosRealizadosController : ControllerBase
{
    private readonly IEstudioRealizadoServicio _servicio;

    public EstudiosRealizadosController(IEstudioRealizadoServicio servicio)
    {
        _servicio = servicio;
    }

    // GET /api/estudios-realizados?limite=20 → 200 · sin activos → 204
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string? limite)
    {
        PagedResult<EstudioRealizado> resultado = await _servicio.ListarAsync(limite);

        if (resultado.Datos.Count == 0)
        {
            return NoContent();
        }

        return Ok(resultado);
    }

    // GET /api/estudios-realizados/{id} → 200 con apoyo y beca · 404
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        return Ok(await _servicio.ObtenerPorIdAsync(id));
    }

    // POST /api/estudios-realizados → 201 Created
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearEstudioRealizadoPeticion peticion)
    {
        EstudioRealizado creado = await _servicio.CrearAsync(peticion);
        return Created($"/api/estudios-realizados/{creado.Id}", creado);
    }

    // PUT /api/estudios-realizados/{id} → 200 · 422 · 404 · 409
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Reemplazar(
        int id, [FromBody] ReemplazarEstudioRealizadoPeticion peticion)
    {
        return Ok(await _servicio.ReemplazarAsync(id, peticion));
    }

    // PATCH /api/estudios-realizados/{id} → 200 · 422 · 404 · 409
    [HttpPatch("{id:int}")]
    public async Task<IActionResult> ActualizarParcial(
        int id, [FromBody] ActualizarEstudioRealizadoParcialPeticion peticion)
    {
        return Ok(await _servicio.ActualizarParcialAsync(id, peticion));
    }

    // DELETE /api/estudios-realizados/{id} → 204 · 404 · 409 si tiene hijos activos
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Retirar(int id)
    {
        await _servicio.RetirarAsync(id);
        return NoContent();
    }
}
