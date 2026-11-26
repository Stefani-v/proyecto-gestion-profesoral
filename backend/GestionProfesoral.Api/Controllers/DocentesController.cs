using GestionProfesoral.Api.Atributos;
using Microsoft.AspNetCore.Mvc;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Servicios;

namespace GestionProfesoral.Api.Controllers
{
    [ApiController]
    [Route("api/docentes")]
[RequierePermiso("interfaz.docentes")]
    public class DocentesController : ControllerBase
    {
        private readonly IServicioDocente _servicio;

        public DocentesController(IServicioDocente servicio)
        {
            _servicio = servicio;
        }

        [HttpGet]
        public async Task<IActionResult> Listar([FromQuery] string? limite)
        {
            PagedResult<Docente> resultado = await _servicio.ListarAsync(limite);
            if (resultado.Datos.Count == 0)
            {
                return NoContent();
            }
            return Ok(resultado);
        }

        [HttpGet("{cedula}")]
        public async Task<IActionResult> ObtenerPorCedula(int cedula)
        {
            var docente = await _servicio.ObtenerPorCedulaAsync(cedula);
            return Ok(docente);
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] Docente docente)
        {
            var creado = await _servicio.CrearAsync(docente);
            return StatusCode(201, creado);
        }

        [HttpPut("{cedula}")]
        public async Task<IActionResult> Reemplazar(int cedula, [FromBody] Docente docente)
        {
            var actualizado = await _servicio.ReemplazarAsync(cedula, docente);
            return Ok(actualizado);
        }

        [HttpPatch("{cedula}")]
        public async Task<IActionResult> ActualizarParcial(int cedula, [FromBody] Dictionary<string, object?> campos)
        {
            var actualizado = await _servicio.ActualizarParcialAsync(cedula, campos);
            return Ok(actualizado);
        }

        [HttpDelete("{cedula}")]
        public async Task<IActionResult> Eliminar(int cedula)
        {
            await _servicio.EliminarAsync(cedula);
            return NoContent();
        }
    }
}
