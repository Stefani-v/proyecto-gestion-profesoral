using Microsoft.AspNetCore.Mvc;
using GestionProfesoral.Api.Modelos;

namespace GestionProfesoral.Api.Controllers
{
    [ApiController]
    [Route("api/docente_departamento")]
    public class DocenteDepartamentosController : ControllerBase
    {
        [HttpGet]
        public IActionResult Listar() => Ok(new List<DocenteDepartamento>());

        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(int id) => Ok(new DocenteDepartamento { Id = id, DocenteId = 1, DepartamentoId = 2 });

        [HttpPost]
        public IActionResult Crear([FromBody] DocenteDepartamento model) => StatusCode(201, model);

        [HttpPut("{id}")]
        public IActionResult Reemplazar(int id, [FromBody] DocenteDepartamento model) => Ok(model);

        [HttpPatch("{id}")]
        public IActionResult ActualizarParcial(int id, [FromBody] DocenteDepartamento model) => NoContent();

        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id) => NoContent();
    }
}
