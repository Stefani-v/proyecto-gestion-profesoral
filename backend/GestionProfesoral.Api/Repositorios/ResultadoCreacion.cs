namespace GestionProfesoral.Api.Repositorios;

// Resultado de los procedimientos de creación de las relaciones uno a uno
// (apoyo_profesoral, beca) y de la tabla puente estudio_ac.
//
// El SP devuelve un primer result set con el estado:
//   · "nueva"      → no existía fila: la API responde 201
//   · "reactivada" → existía retirada: la API responde 200
//   · "existente"  → ya hay una fila activa (o la pareja ya está ocupada): 409
//
// `Fila` solo viene cuando el estado es "nueva" o "reactivada".
public record ResultadoCreacion<T>(string Estado, T? Fila);
