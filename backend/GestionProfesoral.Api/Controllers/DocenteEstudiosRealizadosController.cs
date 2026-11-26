using GestionProfesoral.Api.Atributos;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace GestionProfesoral.Api.Controllers;

// Endpoints anidados del detalle del docente (6_contracts.md, sección 3):
//   GET  /api/docentes/{cedula}/estudios-realizados?limite=20
//   POST /api/docentes/{cedula}/estudios-realizados   (lote transaccional)
//
// El `docente` de cada fila es SIEMPRE el de la URL; no se acepta en el body.
[ApiController]
[Route("api/docentes/{cedula:int}/estudios-realizados")]
[RequierePermiso("interfaz.docentes")]
public class DocenteEstudiosRealizadosController : ControllerBase
{
    private readonly IEstudioRealizadoServicio _servicio;

    public DocenteEstudiosRealizadosController(IEstudioRealizadoServicio servicio)
    {
        _servicio = servicio;
    }

    // GET → 200 con {total, limite, datos} · 204 si el docente no tiene estudios
    [HttpGet]
    public async Task<IActionResult> Listar(int cedula, [FromQuery] string? limite)
    {
        PagedResult<EstudioRealizadoDetalle> resultado =
            await _servicio.ListarPorDocenteAsync(cedula, limite);

        if (resultado.Datos.Count == 0)
        {
            return NoContent();
        }

        return Ok(resultado);
    }

    // POST → 201 {datos: [...]}; una fila inválida = 422 y no se guarda ninguna
    [HttpPost]
    public async Task<IActionResult> CrearLote(
        int cedula, [FromBody] CrearEstudiosRealizadosLotePeticion peticion)
    {
        List<EstudioRealizado> creados =
            await _servicio.CrearLoteAsync(cedula, peticion);

        return Created($"/api/docentes/{cedula}/estudios-realizados",
            new { datos = creados });
    }
}
