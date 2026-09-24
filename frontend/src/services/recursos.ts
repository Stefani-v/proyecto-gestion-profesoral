// Operaciones HTTP de un recurso. Un nivel por encima del cliente genérico:
// aquí se sabe que un recurso se lita/crea/reeemplaza/retira y cómo armar la
// URL. Los componentes no construyen rutas a mano (Dependency Inversion:
// dependen de estas funciones, no de fetch ni de la forma del endpoint).

import { pedirJson } from "./api";
import type { DefinicionRecurso, Registro, RespuestaPagina } from "../modelos/recurso";

// Total de activos y página con ?limite= (default del contrato §Paginación).
// El listado vacío responde 204 sin cuerpo: lo traducimos a una página en 0.
export async function listar(def: DefinicionRecurso, limite = 20) {
  const pagina = await pedirJson<RespuestaPagina<Registro> | undefined>(
    `/api/${def.ruta}?limite=${limite}`,
  );
  return pagina ?? { total: 0, limite, datos: [] };
}

export function obtenerLos20(def: DefinicionRecurso) {
  return listar(def, 20);
}

export function crear(def: DefinicionRecurso, cuerpo: Registro) {
  return pedirJson<Registro>(`/api/${def.ruta}`, {
    method: "POST",
    body: JSON.stringify(cuerpo),
  });
}

// Reemplazo completo (PUT): la clave va en la URL y debe coincidir con la
// del cuerpo (el 422 lo valida la API, contract.md).
export function reemplazar(def: DefinicionRecurso, clave: string, cuerpo: Registro) {
  return pedirJson<Registro>(`/api/${def.ruta}/${encodeURIComponent(clave)}`, {
    method: "PUT",
    body: JSON.stringify(cuerpo),
  });
}

export function retirar(def: DefinicionRecurso, clave: string) {
  return pedirJson<void>(`/api/${def.ruta}/${encodeURIComponent(clave)}`, {
    method: "DELETE",
  });
}