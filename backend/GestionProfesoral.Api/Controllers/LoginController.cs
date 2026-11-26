using GestionProfesoral.Api.Atributos;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionProfesoral.Api.Controllers;

[ApiController]
[Route("api/login")]
[AllowAnonymous]
public class LoginController : ControllerBase
{
    private readonly IAutenticacionServicio _servicio;

    public LoginController(IAutenticacionServicio servicio) => _servicio = servicio;

    // POST /api/login → 200 {token, expiraEn, usuario} · 401 · 422
    [HttpPost]
    public async Task<IActionResult> IniciarSesion([FromBody] LoginPeticion peticion)
    {
        LoginRespuesta respuesta = await _servicio.IniciarSesionAsync(peticion);
        return Ok(respuesta);
    }
}
