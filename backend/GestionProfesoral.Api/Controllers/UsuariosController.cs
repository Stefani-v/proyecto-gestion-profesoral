using GestionProfesoral.Api.Atributos;
using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace GestionProfesoral.Api.Controllers;

[ApiController]
[Route("api/usuarios")]
[RequierePermiso("interfaz.usuarios")]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioServicio _servicio;

    public UsuariosController(IUsuarioServicio servicio) => _servicio = servicio;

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
    public async Task<IActionResult> Crear([FromBody] CrearUsuarioPeticion peticion)
    {
        var creado = await _servicio.CrearAsync(peticion);
        return Created($"/api/usuarios/{creado.Id}", creado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Reemplazar(int id, [FromBody] ReemplazarUsuarioPeticion peticion)
    {
        return Ok(await _servicio.ReemplazarAsync(id, peticion));
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> ActualizarParcial(int id, [FromBody] ActualizarUsuarioParcialPeticion peticion)
    {
        return Ok(await _servicio.ActualizarParcialAsync(id, peticion));
    }

    [HttpPut("{id:int}/password")]
    public async Task<IActionResult> CambiarPassword(int id, [FromBody] CambiarPasswordPeticion peticion)
    {
        await _servicio.CambiarPasswordAsync(id, peticion);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Retirar(int id)
    {
        string? username = User.FindFirst("unique_name")?.Value
                        ?? User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value
                        ?? User.Identity?.Name;
        await _servicio.RetirarAsync(id, username ?? "");
        return NoContent();
    }

    [HttpPost("{id:int}/roles")]
    public async Task<IActionResult> AsignarRol(int id, [FromBody] AsignarRolPeticion peticion)
    {
        if (peticion.RolId is null)
        {
            throw new ValidacionExcepcion(new DetalleValidacion("rolId", "El campo rolId es obligatorio."));
        }

        bool creado = await _servicio.AsignarRolAsync(id, peticion.RolId.Value);
        var cuerpo = new { usuarioId = id, rolId = peticion.RolId.Value, creado };

        if (creado)
        {
            return StatusCode(StatusCodes.Status201Created, cuerpo);
        }
        return Ok(cuerpo);
    }

    [HttpDelete("{id:int}/roles/{rolId:int}")]
    public async Task<IActionResult> RetirarRol(int id, int rolId)
    {
        await _servicio.RetirarRolAsync(id, rolId);
        return NoContent();
    }
}
