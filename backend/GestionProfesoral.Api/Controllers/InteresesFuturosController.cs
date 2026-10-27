using Microsoft.AspNetCore.Mvc;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Controllers
{
    [ApiController]
    [Route("api/intereses_futuros")]
    public class InteresesFuturosController : ControllerBase
    {
        [HttpGet]
        public IActionResult Listar() => Ok(new List<InteresFuturo>());

        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(int id) => Ok(new InteresFuturo { Id = id, DocenteId = 1, Descripcion = "Investigación en IA" });

        [HttpPost]
        public IActionResult Crear([FromBody] InteresFuturo model) => StatusCode(201, model);

        [HttpPut("{id}")]
        public IActionResult Reemplazar(int id, [FromBody] InteresFuturo model) => Ok(model);

        [HttpPatch("{id}")]
        public IActionResult ActualizarParcial(int id, [FromBody] InteresFuturo model) => NoContent();

        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id) => NoContent();
    }
}
