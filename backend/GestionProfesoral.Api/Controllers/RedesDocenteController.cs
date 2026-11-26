using GestionProfesoral.Api.Atributos;
using Microsoft.AspNetCore.Mvc;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Servicios;

namespace GestionProfesoral.Api.Controllers
{
    [ApiController]
    [Route("api/redes-docente")]
[RequierePermiso("interfaz.redes-docente")]
    public class RedesDocenteController : ControllerBase
    {
        private readonly IServicioRedDocente _servicio;

        public RedesDocenteController(IServicioRedDocente servicio)
        {
            _servicio = servicio;
        }

        [HttpGet]
        public async Task<IActionResult> Listar([FromQuery] string? limite)
        {
            PagedResult<RedDocente> resultado = await _servicio.ListarAsync(limite);
            if (resultado.Datos.Count == 0)
            {
                return NoContent();
            }
            return Ok(resultado);
        }

        [HttpGet("{red}/{docente}")]
        public async Task<IActionResult> Obtener(int red, int docente)
        {
            var r = await _servicio.ObtenerAsync(red, docente);
            return Ok(r);
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] RedDocente redDocente)
        {
            var creado = await _servicio.CrearAsync(redDocente);
            return StatusCode(201, creado);
        }

        [HttpPut("{red}/{docente}")]
        public async Task<IActionResult> Reemplazar(int red, int docente, [FromBody] RedDocente redDocente)
        {
            var actualizado = await _servicio.ReemplazarAsync(red, docente, redDocente);
            return Ok(actualizado);
        }

        [HttpPatch("{red}/{docente}")]
        public async Task<IActionResult> ActualizarParcial(int red, int docente, [FromBody] Dictionary<string, object?> campos)
        {
            var actualizado = await _servicio.ActualizarParcialAsync(red, docente, campos);
            return Ok(actualizado);
        }

        [HttpDelete("{red}/{docente}")]
        public async Task<IActionResult> Eliminar(int red, int docente)
        {
            await _servicio.EliminarAsync(red, docente);
            return NoContent();
        }
    }
}
