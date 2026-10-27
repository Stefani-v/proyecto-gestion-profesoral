using Microsoft.AspNetCore.Mvc;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Excepciones;

namespace GestionProfesoral.Api.Controllers
{
    [ApiController]
    [Route("api/docente")]
    public class DocentesController : ControllerBase
    {
        [HttpGet]
        public IActionResult Listar() => Ok(new List<Docente>());

        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(int id)
        {
            if (id <= 0) throw new NoEncontradoExcepcion("Docente no encontrado.");
            return Ok(new Docente { Id = id, Nombre = "Docente Prueba", Cedula = "123456", Email = "docente@itm.edu.co" });
        }

        [HttpPost]
        public IActionResult Crear([FromBody] Docente model)
        {
            if (model.Cedula == "999999")
            {
                throw new ConflictoExcepcion("Ya existe un docente registrado con el número de cédula proporcionado.");
            }
            return StatusCode(201, model);
        }

        [HttpPut("{id}")]
        public IActionResult Reemplazar(int id, [FromBody] Docente model) => Ok(model);

        [HttpPatch("{id}")]
        public IActionResult ActualizarParcial(int id, [FromBody] Docente model) => NoContent();

        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id) => NoContent();
    }
}
