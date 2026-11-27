using GestionProfesoral.Api.Atributos;
using Microsoft.AspNetCore.Mvc;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Servicios;

namespace GestionProfesoral.Api.Controllers
{
    [ApiController]
    [Route("api/intereses-futuros")]
[RequierePermiso("interfaz.intereses-futuros")]
    public class InteresesFuturosController : ControllerBase
    {
        private readonly IServicioInteresFuturo _servicio;

        public InteresesFuturosController(IServicioInteresFuturo servicio)
        {
            _servicio = servicio;
        }

        [HttpGet]
        public async Task<IActionResult> Listar([FromQuery] string? limite)
        {
            PagedResult<InteresFuturo> resultado = await _servicio.ListarAsync(limite);
            if (resultado.Datos.Count == 0)
            {
                return NoContent();
            }
            return Ok(resultado);
        }

        [HttpGet("{docente}/{terminoClave}")]
        public async Task<IActionResult> Consultar(int docente, string terminoClave)
        {
            return Ok(await _servicio.ConsultarAsync(docente, terminoClave));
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
