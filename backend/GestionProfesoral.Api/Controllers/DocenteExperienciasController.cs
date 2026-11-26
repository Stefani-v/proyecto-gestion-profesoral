using GestionProfesoral.Api.Atributos;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace GestionProfesoral.Api.Controllers;

// Endpoints anidados del detalle del docente (6_contracts.md, sección 3):
//   GET  /api/docentes/{cedula}/experiencias?limite=20
//   POST /api/docentes/{cedula}/experiencias   (lote transaccional)
//
// El `docente` de cada fila es SIEMPRE el de la URL; no se acepta en el body.
[ApiController]
[Route("api/docentes/{cedula:int}/experiencias")]
[RequierePermiso("interfaz.docentes")]
public class DocenteExperienciasController : ControllerBase
{
    private readonly IServicioExperiencia _servicio;

    public DocenteExperienciasController(IServicioExperiencia servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<IActionResult> Listar(int cedula, [FromQuery] string? limite)
    {
        PagedResult<Experiencia> resultado =
            await _servicio.ListarPorDocenteAsync(cedula, limite);

        if (resultado.Datos.Count == 0)
        {
            return NoContent();
        }

        return Ok(resultado);
    }

    [HttpPost]
    public async Task<IActionResult> CrearLote(
        int cedula, [FromBody] CrearExperienciasLotePeticion peticion)
    {
        List<Experiencia> creadas =
            await _servicio.CrearLoteAsync(cedula, peticion);

        return Created($"/api/docentes/{cedula}/experiencias",
            new { datos = creadas });
    }
}
