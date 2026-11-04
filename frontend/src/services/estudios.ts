// Operaciones HTTP de las cuatro tablas de Santiago. Los componentes no
// construyen rutas ni conocen el contrato: llaman a estas funciones.
//
// El listado vacío llega como 204 sin cuerpo (`pedirJson` devuelve undefined),
// así que se traduce a un arreglo vacío.

import { pedirJson } from "./api";
import type { RespuestaPagina } from "../modelos/recurso";
import type {
  ApoyoProfesoral,
  Beca,
  EstudioAc,
  EstudioRealizado,
  EstudioRealizadoDetalle,
  DocenteDetalle,
  EvaluacionDocente,
  Experiencia,
  Reconocimiento,
} from "../modelos/estudios";

type Cuerpo = Record<string, unknown>;

async function listar<T>(ruta: string, limite = 20): Promise<T[]> {
  const pagina = await pedirJson<RespuestaPagina<T> | undefined>(
    `/api/${ruta}?limite=${limite}`,
  );
  return pagina?.datos ?? [];
}

// ---------- estudios_realizados ----------

export function listarEstudios(limite = 20) {
  return listar<EstudioRealizado>("estudios-realizados", limite);
}

export function obtenerEstudio(id: number) {
  return pedirJson<EstudioRealizadoDetalle>(`/api/estudios-realizados/${id}`);
}

export function crearEstudio(cuerpo: Cuerpo) {
  return pedirJson<EstudioRealizado>("/api/estudios-realizados", {
    method: "POST",
    body: JSON.stringify(cuerpo),
  });
}

export function reemplazarEstudio(id: number, cuerpo: Cuerpo) {
  return pedirJson<EstudioRealizado>(`/api/estudios-realizados/${id}`, {
    method: "PUT",
    body: JSON.stringify(cuerpo),
  });
}

export function retirarEstudio(id: number) {
  return pedirJson<void>(`/api/estudios-realizados/${id}`, { method: "DELETE" });
}

// ---------- apoyo_profesoral (uno a uno) ----------

export function listarApoyos(limite = 20) {
  return listar<ApoyoProfesoral>("apoyos-profesorales", limite);
}

export function crearApoyo(cuerpo: Cuerpo) {
  // 201 si es nueva; 200 si reactiva una retirada.
  return pedirJson<ApoyoProfesoral>("/api/apoyos-profesorales", {
    method: "POST",
    body: JSON.stringify(cuerpo),
  });
}

export function reemplazarApoyo(estudios: number, cuerpo: Cuerpo) {
  return pedirJson<ApoyoProfesoral>(`/api/apoyos-profesorales/${estudios}`, {
    method: "PUT",
    body: JSON.stringify(cuerpo),
  });
}

export function retirarApoyo(estudios: number) {
  return pedirJson<void>(`/api/apoyos-profesorales/${estudios}`, {
    method: "DELETE",
  });
}

// ---------- beca (uno a uno) ----------

export function listarBecas(limite = 20) {
  return listar<Beca>("becas", limite);
}

export function crearBeca(cuerpo: Cuerpo) {
  return pedirJson<Beca>("/api/becas", {
    method: "POST",
    body: JSON.stringify(cuerpo),
  });
}

export function reemplazarBeca(estudios: number, cuerpo: Cuerpo) {
  return pedirJson<Beca>(`/api/becas/${estudios}`, {
    method: "PUT",
    body: JSON.stringify(cuerpo),
  });
}

export function retirarBeca(estudios: number) {
  return pedirJson<void>(`/api/becas/${estudios}`, { method: "DELETE" });
}

// ---------- estudio_ac (tabla puente sin PUT/PATCH) ----------

export function listarEstudiosArea(limite = 20) {
  return listar<EstudioAc>("estudios-area", limite);
}

export function crearEstudioAc(cuerpo: Cuerpo) {
  return pedirJson<EstudioAc>("/api/estudios-area", {
    method: "POST",
    body: JSON.stringify(cuerpo),
  });
}

export function retirarEstudioAc(estudio: number, areaConocimiento: string) {
  return pedirJson<void>(
    `/api/estudios-area/${estudio}/${encodeURIComponent(areaConocimiento)}`,
    { method: "DELETE" },
  );
}


// ---------- detalle del docente ----------

export function obtenerDocente(cedula: number) {
  return pedirJson<DocenteDetalle>(`/api/docentes/${cedula}`);
}

export function crearEstudiosLote(cedula: number, filas: Cuerpo[]) {
  return pedirJson<{ datos: EstudioRealizado[] }>(
    `/api/docentes/${cedula}/estudios-realizados`,
    {
      method: "POST",
      body: JSON.stringify({ filas }),
    },
  );
}

export function crearEvaluacionesLote(cedula: number, filas: Cuerpo[]) {
  return pedirJson<{ datos: EvaluacionDocente[] }>(
    `/api/docentes/${cedula}/evaluaciones-docente`,
    {
      method: "POST",
      body: JSON.stringify({ filas }),
    },
  );
}

export function crearExperienciasLote(cedula: number, filas: Cuerpo[]) {
  return pedirJson<{ datos: Experiencia[] }>(
    `/api/docentes/${cedula}/experiencias`,
    {
      method: "POST",
      body: JSON.stringify({ filas }),
    },
  );
}

export function crearReconocimientosLote(cedula: number, filas: Cuerpo[]) {
  return pedirJson<{ datos: Reconocimiento[] }>(
    `/api/docentes/${cedula}/reconocimientos`,
    {
      method: "POST",
      body: JSON.stringify({ filas }),
    },
  );
}
