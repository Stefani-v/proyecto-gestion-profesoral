// Operaciones HTTP de un recurso.
import { pedirJson } from "./api";
import type { DefinicionRecurso, Registro, RespuestaPagina } from "../modelos/recurso";

// Claves compuestas v2
const RUTAS_COMPUESTAS: Record<string, (fila: Registro) => string> = {
  "vinculaciones-docente": (fila) => `${fila.docente}/${fila.programa}`,
  "intereses-futuros": (fila) => `${fila.docente}/${encodeURIComponent(String(fila.terminoClave))}`,
  "redes-docente": (fila) => `${fila.red}/${fila.docente}`,
};

const RUTAS_COMPUESTAS_POR_CLAVE: Record<string, (_def: DefinicionRecurso, _clave: string, cuerpo?: Registro) => string> = {
  "vinculaciones-docente": (_def, _clave, cuerpo) => {
    if (cuerpo?.docente && cuerpo?.programa) return `${cuerpo.docente}/${cuerpo.programa}`;
    return _clave;
  },
  "intereses-futuros": (_def, _clave, cuerpo) => {
    if (cuerpo?.docente && cuerpo?.terminoClave) return `${cuerpo.docente}/${encodeURIComponent(String(cuerpo.terminoClave))}`;
    return _clave;
  },
  "redes-docente": (_def, _clave, cuerpo) => {
    if (cuerpo?.red && cuerpo?.docente) return `${cuerpo.red}/${cuerpo.docente}`;
    return _clave;
  },
};

export async function listar(def: DefinicionRecurso, limite = 20): Promise<RespuestaPagina<Registro>> {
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

export function reemplazar(def: DefinicionRecurso, clave: string, cuerpo: Registro) {
  const builder = RUTAS_COMPUESTAS_POR_CLAVE[def.ruta];
  const rutaClave = typeof builder === "function" ? builder(def, clave, cuerpo) : encodeURIComponent(clave);
  return pedirJson<Registro>(`/api/${def.ruta}/${rutaClave}`, {
    method: "PUT",
    body: JSON.stringify(cuerpo),
  });
}

export function retirar(def: DefinicionRecurso, clave: string, fila?: Registro) {
  const builder = RUTAS_COMPUESTAS[def.ruta];
  const rutaClave = typeof builder === "function" && fila ? builder(fila) : encodeURIComponent(clave);
  return pedirJson<void>(`/api/${def.ruta}/${rutaClave}`, {
    method: "DELETE",
  });
}

export function construirRutaClave(def: DefinicionRecurso, fila: Registro) {
  const builder = RUTAS_COMPUESTAS[def.ruta];
  if (typeof builder === "function") return builder(fila);
  return String(fila[def.campoClave]);
}