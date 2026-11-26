using GestionProfesoral.Api.Atributos;
using Microsoft.AspNetCore.Mvc;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Servicios;

namespace GestionProfesoral.Api.Controllers
{
    [ApiController]
    [Route("api/experiencias")]
[RequierePermiso("interfaz.experiencias")]
    public class ExperienciasController : ControllerBase
    {
        private readonly IServicioExperiencia _servicio;

        public ExperienciasController(IServicioExperiencia servicio)
        {
            _servicio = servicio;
        }

        [HttpGet]
        public async Task<IActionResult> Listar([FromQuery] string? limite)
        {
            PagedResult<Experiencia> resultado = await _servicio.ListarAsync(limite);
            if (resultado.Datos.Count == 0)
            {
                return NoContent();
            }
            return Ok(resultado);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Obtener(int id)
        {
            var e = await _servicio.ObtenerPorIdAsync(id);
            return Ok(e);
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] Experiencia experiencia)
        {
            var creado = await _servicio.CrearAsync(experiencia);
            return StatusCode(201, creado);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Reemplazar(int id, [FromBody] Experiencia experiencia)
        {
            var actualizado = await _servicio.ReemplazarAsync(id, experiencia);
            return Ok(actualizado);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> ActualizarParcial(int id, [FromBody] Dictionary<string, object?> campos)
        {
            var actualizado = await _servicio.ActualizarParcialAsync(id, campos);
            return Ok(actualizado);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _servicio.EliminarAsync(id);
            return NoContent();
        }
    }
}
