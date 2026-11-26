using GestionProfesoral.Api.Atributos;
using Microsoft.AspNetCore.Mvc;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Servicios;

namespace GestionProfesoral.Api.Controllers
{
    [ApiController]
    [Route("api/evaluaciones-docente")]
[RequierePermiso("interfaz.evaluaciones-docente")]
    public class EvaluacionesDocenteController : ControllerBase
    {
        private readonly IServicioEvaluacionDocente _servicio;

        public EvaluacionesDocenteController(IServicioEvaluacionDocente servicio)
        {
            _servicio = servicio;
        }

        [HttpGet]
        public async Task<IActionResult> Listar([FromQuery] string? limite)
        {
            PagedResult<EvaluacionDocente> resultado = await _servicio.ListarAsync(limite);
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
        public async Task<IActionResult> Crear([FromBody] EvaluacionDocente evaluacion)
        {
            var creado = await _servicio.CrearAsync(evaluacion);
            return StatusCode(201, creado);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Reemplazar(int id, [FromBody] EvaluacionDocente evaluacion)
        {
            var actualizado = await _servicio.ReemplazarAsync(id, evaluacion);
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
