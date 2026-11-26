using GestionProfesoral.Api.Atributos;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace GestionProfesoral.Api.Controllers;

// Endpoints de la tabla puente `estudio_ac` (ruta /api/estudios-area).
// SOLO GET, POST y DELETE: no se declaran PUT ni PATCH, así que el routing
// responde 405 Method Not Allowed (6_contracts.md, sección 11).
[ApiController]
[Route("api/estudios-area")]
[RequierePermiso("interfaz.estudios-realizados")]
public class EstudiosAreaController : ControllerBase
{
    private readonly IEstudioAcServicio _servicio;

    public EstudiosAreaController(IEstudioAcServicio servicio)
    {
        _servicio = servicio;
    }

    // GET /api/estudios-area?limite=20 → 200 · 204 si vacío
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string? limite)
    {
        PagedResult<EstudioAc> resultado = await _servicio.ListarAsync(limite);

        if (resultado.Datos.Count == 0)
        {
            return NoContent();
        }

        return Ok(resultado);
    }

    // GET /api/estudios-area/{estudio}/{areaConocimiento} → 200 · 404
    [HttpGet("{estudio:int}/{areaConocimiento}")]
    public async Task<IActionResult> ObtenerPorClave(int estudio, string areaConocimiento)
    {
        return Ok(await _servicio.ObtenerPorClaveAsync(estudio, areaConocimiento));
    }

    // POST → 201 · 409 si la pareja ya existe o si estudio/área no está activo
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearEstudioAcPeticion peticion)
    {
        EstudioAc creada = await _servicio.CrearAsync(peticion);

        return Created(
            $"/api/estudios-area/{creada.Estudio}/{creada.AreaConocimiento}",
            creada);
    }

    // DELETE /api/estudios-area/{estudio}/{areaConocimiento} → 204 · 404
    [HttpDelete("{estudio:int}/{areaConocimiento}")]
    public async Task<IActionResult> Retirar(int estudio, string areaConocimiento)
    {
        await _servicio.RetirarAsync(estudio, areaConocimiento);
        return NoContent();
    }
}
