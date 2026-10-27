// Traducción de los errores de la API a algo que la vista puede pintar.
// No inventa mensajes: usa el `mensaje` del sobre (409/404) y los `detalles`
// del 422; solo cae a un texto genérico si la excepción no es de la API.

import { ErrorApi, ErrorDetallado } from "./api";

export function mensajeError(error: unknown): string {
  if (error instanceof ErrorApi) {
    return error.message;
  }
  return "Ocurrió un error inesperado.";
}

export function erroresPorCampo(error: unknown): Record<string, string> {
  if (error instanceof ErrorDetallado) {
    const porCampo: Record<string, string> = {};
    for (const detalle of error.detalles) {
      porCampo[detalle.campo] = detalle.mensaje;
    }
    return porCampo;
  }
  return {};
}
