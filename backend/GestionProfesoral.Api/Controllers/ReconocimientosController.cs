using GestionProfesoral.Api.Atributos;
using Microsoft.AspNetCore.Mvc;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Servicios;

namespace GestionProfesoral.Api.Controllers
{
    [ApiController]
    [Route("api/reconocimientos")]
[RequierePermiso("interfaz.reconocimientos")]
    public class ReconocimientosController : ControllerBase
    {
        private readonly IServicioReconocimiento _servicio;

        public ReconocimientosController(IServicioReconocimiento servicio)
        {
            _servicio = servicio;
        }

        [HttpGet]
        public async Task<IActionResult> Listar([FromQuery] string? limite)
        {
            PagedResult<Reconocimiento> resultado = await _servicio.ListarAsync(limite);
            if (resultado.Datos.Count == 0)
            {
                return NoContent();
            }
            return Ok(resultado);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Obtener(int id)
        {
            var r = await _servicio.ObtenerPorIdAsync(id);
            return Ok(r);
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] Reconocimiento reconocimiento)
        {
            var creado = await _servicio.CrearAsync(reconocimiento);
            return StatusCode(201, creado);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Reemplazar(int id, [FromBody] Reconocimiento reconocimiento)
        {
            var actualizado = await _servicio.ReemplazarAsync(id, reconocimiento);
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
