using Microsoft.AspNetCore.Mvc;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Servicios;

namespace GestionProfesoral.Api.Controllers
{
    [ApiController]
    [Route("api/intereses-futuros")]
    public class InteresesFuturosController : ControllerBase
    {
        private readonly IServicioInteresFuturo _servicio;

        public InteresesFuturosController(IServicioInteresFuturo servicio)
        {
            _servicio = servicio;
        }

        [HttpGet]
        public async Task<IActionResult> Listar([FromQuery] int? limite)
        {
            var resultado = await _servicio.ListarAsync(limite);
            return Ok(resultado);
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] InteresFuturo interes)
        {
            var creado = await _servicio.CrearAsync(interes);
            return StatusCode(201, creado);
        }

        [HttpDelete("{docente}/{terminoClave}")]
        public async Task<IActionResult> Eliminar(int docente, string terminoClave)
        {
            await _servicio.EliminarAsync(docente, terminoClave);
            return NoContent();
        }
    }
}
