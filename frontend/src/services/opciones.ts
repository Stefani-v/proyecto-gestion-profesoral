// Opciones de desplegables servidas por /api/opciones/{recurso}.
// Se cachean por recurso para que varias FK del mismo formulario no repitan
// la petición. Un fallo limpia la caché para permitir reintentar.

import { pedirJson } from "./api";

export interface Opcion {
  clave: string;
  etiqueta: string;
}

const cache = new Map<string, Promise<Opcion[]>>();

export function obtenerOpciones(recurso: string): Promise<Opcion[]> {
  const existente = cache.get(recurso);
  if (existente) return existente;

  const peticion = pedirJson<{ datos: Opcion[] } | undefined>(
    `/api/opciones/${encodeURIComponent(recurso)}`,
  )
    .then((respuesta) => respuesta?.datos ?? [])
    .catch((error) => {
      cache.delete(recurso);
      throw error;
    });

  cache.set(recurso, peticion);
  return peticion;
}
