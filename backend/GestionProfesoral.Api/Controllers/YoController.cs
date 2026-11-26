using GestionProfesoral.Api.Atributos;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace GestionProfesoral.Api.Controllers;

[ApiController]
[Route("api/yo")]
[SoloAutenticado]
public class YoController : ControllerBase
{
    private readonly IAccesoServicio _servicio;

    public YoController(IAccesoServicio servicio) => _servicio = servicio;

    // GET /api/yo → 200 {usuario, roles, permisos} · 401
    [HttpGet]
    public async Task<IActionResult> Obtener()
    {
        // El username viene del token validado por JwtBearer.
        string? username = User.FindFirst("unique_name")?.Value
                        ?? User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value
                        ?? User.Identity?.Name;

        if (string.IsNullOrWhiteSpace(username))
        {
            throw new GestionProfesoral.Api.Excepciones.NoAutenticadoExcepcion("Debe iniciar sesión.");
        }

        YoRespuesta? yo = await _servicio.ObtenerYoAsync(username);

        if (yo is null)
        {
            throw new GestionProfesoral.Api.Excepciones.NoAutenticadoExcepcion("Debe iniciar sesión.");
        }

        return Ok(yo);
    }
}
