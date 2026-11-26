using GestionProfesoral.Api.Atributos;
using Microsoft.AspNetCore.Mvc;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Servicios;

namespace GestionProfesoral.Api.Controllers
{
    [ApiController]
    [Route("api/vinculaciones-docente")]
[RequierePermiso("interfaz.vinculaciones-docente")]
    public class VinculacionesDocenteController : ControllerBase
    {
        private readonly IServicioVinculacionDocente _servicio;

        public VinculacionesDocenteController(IServicioVinculacionDocente servicio)
        {
            _servicio = servicio;
        }

        [HttpGet]
        public async Task<IActionResult> Listar([FromQuery] string? limite)
        {
            PagedResult<VinculacionDocente> resultado = await _servicio.ListarAsync(limite);
            if (resultado.Datos.Count == 0)
            {
                return NoContent();
            }
            return Ok(resultado);
        }

        [HttpGet("{docente}/{programa}")]
        public async Task<IActionResult> Obtener(int docente, int programa)
        {
            var v = await _servicio.ObtenerAsync(docente, programa);
            return Ok(v);
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] VinculacionDocente vinculacion)
        {
            var creado = await _servicio.CrearAsync(vinculacion);
            return StatusCode(201, creado);
        }

        [HttpPut("{docente}/{programa}")]
        public async Task<IActionResult> Reemplazar(int docente, int programa, [FromBody] VinculacionDocente vinculacion)
        {
            var actualizado = await _servicio.ReemplazarAsync(docente, programa, vinculacion);
            return Ok(actualizado);
        }

        [HttpPatch("{docente}/{programa}")]
        public async Task<IActionResult> ActualizarParcial(int docente, int programa, [FromBody] Dictionary<string, object?> campos)
        {
            var actualizado = await _servicio.ActualizarParcialAsync(docente, programa, campos);
            return Ok(actualizado);
        }

        [HttpDelete("{docente}/{programa}")]
        public async Task<IActionResult> Eliminar(int docente, int programa)
        {
            await _servicio.EliminarAsync(docente, programa);
            return NoContent();
        }
    }
}
