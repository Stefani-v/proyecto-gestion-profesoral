using GestionProfesoral.Api.Atributos;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Repositorios;
using GestionProfesoral.Api.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace GestionProfesoral.Api.Controllers;

// Endpoints de `apoyo_profesoral` (relación uno a uno con estudios).
[ApiController]
[Route("api/apoyos-profesorales")]
[RequierePermiso("interfaz.estudios-realizados")]
public class ApoyosProfesoralesController : ControllerBase
{
    private readonly IApoyoProfesoralServicio _servicio;

    public ApoyosProfesoralesController(IApoyoProfesoralServicio servicio)
    {
        _servicio = servicio;
    }

    // GET /api/apoyos-profesorales?limite=20 → 200 · 204 si vacío
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string? limite)
    {
        PagedResult<ApoyoProfesoral> resultado = await _servicio.ListarAsync(limite);

        if (resultado.Datos.Count == 0)
        {
            return NoContent();
        }

        return Ok(resultado);
    }

    // GET /api/apoyos-profesorales/{estudios} → 200 · 404
    [HttpGet("{estudios:int}")]
    public async Task<IActionResult> ObtenerPorId(int estudios)
    {
        return Ok(await _servicio.ObtenerPorIdAsync(estudios));
    }

    // POST → 201 si es nueva · 200 si reactiva una inactiva · 409 si ya hay activa
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearApoyoProfesoralPeticion peticion)
    {
        ResultadoCreacion<ApoyoProfesoral> resultado = await _servicio.CrearAsync(peticion);

        if (resultado.Estado == "reactivada")
        {
            return Ok(resultado.Fila);
        }

        return Created($"/api/apoyos-profesorales/{resultado.Fila!.Estudios}", resultado.Fila);
    }

    // PUT /api/apoyos-profesorales/{estudios} → 200 · 422 · 404 · 409
    [HttpPut("{estudios:int}")]
    public async Task<IActionResult> Reemplazar(
        int estudios, [FromBody] ReemplazarApoyoProfesoralPeticion peticion)
    {
        return Ok(await _servicio.ReemplazarAsync(estudios, peticion));
    }

    // PATCH /api/apoyos-profesorales/{estudios} → 200 · 422 · 404 · 409
    [HttpPatch("{estudios:int}")]
    public async Task<IActionResult> ActualizarParcial(
        int estudios, [FromBody] ActualizarApoyoProfesoralParcialPeticion peticion)
    {
        return Ok(await _servicio.ActualizarParcialAsync(estudios, peticion));
    }

    // DELETE /api/apoyos-profesorales/{estudios} → 204 · 404
    [HttpDelete("{estudios:int}")]
    public async Task<IActionResult> Retirar(int estudios)
    {
        await _servicio.RetirarAsync(estudios);
        return NoContent();
    }
}
