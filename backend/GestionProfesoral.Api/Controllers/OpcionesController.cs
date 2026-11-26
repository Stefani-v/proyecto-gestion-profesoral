using GestionProfesoral.Api.Atributos;
using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace GestionProfesoral.Api.Controllers
{
    [ApiController]
    [Route("api/opciones")]
[SoloAutenticado]
    public class OpcionesController : ControllerBase
    {
        private readonly IOpcionesServicio _servicio;

        public OpcionesController(IOpcionesServicio servicio)
        {
            _servicio = servicio;
        }

        // GET /api/opciones/{recurso}
        // 200 {datos:[{clave, etiqueta}]} | 204 si no hay opciones | 404 recurso desconocido.
        [HttpGet("{recurso}")]
        public async Task<IActionResult> Obtener(string recurso)
        {
            var datos = await _servicio.ObtenerAsync(recurso);
            if (datos is null)
            {
                throw new NoEncontradoExcepcion("Recurso de opciones no encontrado.");
            }

            if (datos.Count == 0)
            {
                return NoContent();
            }

            return Ok(new { datos });
        }
    }
}
