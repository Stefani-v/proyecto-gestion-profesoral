using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Servicios;

// Contrato de negocio de `apoyo_profesoral`.
public interface IApoyoProfesoralServicio
{
    Task<PagedResult<ApoyoProfesoral>> ListarAsync(string? limite);
    Task<ApoyoProfesoral> ObtenerPorIdAsync(int estudios);

    // "nueva" → 201; "reactivada" → 200; "existente" → 409.
    Task<ResultadoCreacion<ApoyoProfesoral>> CrearAsync(CrearApoyoProfesoralPeticion peticion);

    Task<ApoyoProfesoral> ReemplazarAsync(int estudios, ReemplazarApoyoProfesoralPeticion peticion);
    Task<ApoyoProfesoral> ActualizarParcialAsync(int estudios, ActualizarApoyoProfesoralParcialPeticion peticion);
    Task RetirarAsync(int estudios);
}
