using GestionProfesoral.Api.Atributos;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace GestionProfesoral.Api.Controllers;

[ApiController]
[Route("api/roles")]
[RequierePermiso("interfaz.roles")]
public class RolesController : ControllerBase
{
    private readonly IRolServicio _servicio;

    public RolesController(IRolServicio servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string? limite)
    {
        var resultado = await _servicio.ListarAsync(limite);
        if (resultado.Datos.Count == 0) return NoContent();
        return Ok(resultado);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        return Ok(await _servicio.ObtenerPorIdAsync(id));
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearRolPeticion peticion)
    {
        var creado = await _servicio.CrearAsync(peticion);
        return Created($"/api/roles/{creado.Id}", creado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Reemplazar(int id, [FromBody] ReemplazarRolPeticion peticion)
    {
        return Ok(await _servicio.ReemplazarAsync(id, peticion));
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> ActualizarParcial(int id, [FromBody] ActualizarRolParcialPeticion peticion)
    {
        return Ok(await _servicio.ActualizarParcialAsync(id, peticion));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Retirar(int id)
    {
        await _servicio.RetirarAsync(id);
        return NoContent();
    }

    [HttpPut("{id:int}/permisos")]
    public async Task<IActionResult> ReemplazarPermisos(int id, [FromBody] ReemplazarPermisosPeticion peticion)
    {
        var actualizado = await _servicio.ReemplazarPermisosAsync(id, peticion);
        return Ok(actualizado);
    }
}

[ApiController]
[Route("api/rutas")]
[RequierePermiso("interfaz.roles")]
public class RutasController : ControllerBase
{
    private readonly IRolServicio _servicio;

    public RutasController(IRolServicio servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var datos = await _servicio.ListarRutasAsync();
        if (datos.Count == 0) return NoContent();
        return Ok(new { datos });
    }
}
