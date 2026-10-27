using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Servicios;

// Contrato de negocio de `beca`.
public interface IBecaServicio
{
    Task<PagedResult<Beca>> ListarAsync(string? limite);
    Task<Beca> ObtenerPorIdAsync(int estudios);

    // "nueva" → 201; "reactivada" → 200; "existente" → 409.
    Task<ResultadoCreacion<Beca>> CrearAsync(CrearBecaPeticion peticion);

    Task<Beca> ReemplazarAsync(int estudios, ReemplazarBecaPeticion peticion);
    Task<Beca> ActualizarParcialAsync(int estudios, ActualizarBecaParcialPeticion peticion);
    Task RetirarAsync(int estudios);
}
