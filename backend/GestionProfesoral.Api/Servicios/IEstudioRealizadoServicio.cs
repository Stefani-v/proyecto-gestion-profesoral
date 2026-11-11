using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;

namespace GestionProfesoral.Api.Servicios;

// Contrato de negocio de `estudios_realizados`.
public interface IEstudioRealizadoServicio
{
    // El listado global NO incluye los hijos (apoyo/beca).
    Task<PagedResult<EstudioRealizado>> ListarAsync(string? limite);

    // El detalle del docente SÍ incluye apoyo y beca en cada fila.
    Task<PagedResult<EstudioRealizadoDetalle>> ListarPorDocenteAsync(int cedula, string? limite);

    // Detalle completo para el GET /api/docentes/{cedula}: sin tope de página.
    Task<List<EstudioRealizadoDetalle>> ListarTodosPorDocenteAsync(int cedula);

    // El GET por id SÍ incluye apoyo y beca (null cuando no existen).
    Task<EstudioRealizadoDetalle> ObtenerPorIdAsync(int id);
    Task<EstudioRealizado> CrearAsync(CrearEstudioRealizadoPeticion peticion);
    Task<List<EstudioRealizado>> CrearLoteAsync(int cedula, CrearEstudiosRealizadosLotePeticion peticion);
    Task<EstudioRealizado> ReemplazarAsync(int id, ReemplazarEstudioRealizadoPeticion peticion);
    Task<EstudioRealizado> ActualizarParcialAsync(int id, ActualizarEstudioRealizadoParcialPeticion peticion);
    Task RetirarAsync(int id);
}
