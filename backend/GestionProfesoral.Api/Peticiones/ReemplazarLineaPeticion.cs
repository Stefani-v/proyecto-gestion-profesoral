namespace GestionProfesoral.Api.Peticiones;

// Body del PUT /api/lineas-investigacion/{id} — REEMPLAZO COMPLETO (Artículo 8).
//
// Misma forma que el POST: los dos campos son obligatorios y en este verbo
// TAMBIÉN llegan completos — un PUT que olvidara `descripcion` la "borraría
// en silencio", justo lo que el Artículo 8 prohíbe.
//
// Tampoco hay `id` ni `activo`: el id vive en la URL (lo asigna la base, C2)
// y `activo` no lo decide el cliente (Artículo 4). Por lo mismo no existe el
// chequeo "id del cuerpo ≠ id de la URL" de las áreas: aquí el body no trae
// identificador alguno que pudiera contradecir a la ruta.
public class ReemplazarLineaPeticion
{
    public string? Nombre { get; set; }        // obligatorio

    public string? Descripcion { get; set; }   // obligatoria
}
