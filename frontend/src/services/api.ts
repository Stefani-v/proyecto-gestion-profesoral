// Cliente HTTP genérico de la API — habla con /api y traduce el contrato
// del 6_contracts.md y del Artículo 9 (constitution.md) a errores legibles.
// No conoce qué recursos existen: solo JSON + códigos HTTP.

import type { RespuestaPagina } from "../modelos/recurso";
import { obtenerToken, limpiarToken } from "./sesion";

export interface Detalle {
  campo: string;
  mensaje: string;
}

// Errores del frontend, todos llevan un mensaje que se puede pintar.
export class ErrorApi extends Error {
  constructor(
    message: string,
    readonly categoria: string = "error",
  ) {
    super(message);
    this.name = "ErrorApi";
  }
}

// 422 del contrato: {error:"validacion", detalles:[{campo,mensaje}]}.
export class ErrorDetallado extends ErrorApi {
  constructor(readonly detalles: Detalle[]) {
    super("La petición tiene errores de validación.", "validacion");
    this.name = "ErrorDetallado";
  }
}

// Tiempo máximo que esperamos una respuesta. Pasado eso, la API se da por
// caída (Historia 10, criterio 4): el fetch aborta y el aviso llega al usuario.
const TIEMPO_AGOTADO_MS = 8000;

export async function pedirJson<T>(
  ruta: string,
  opciones?: RequestInit,
): Promise<T> {
  let respuesta: Response;

  // AbortController = timeout: sin esto Vite espera el fallo indefinidamente
  // cuando la API no contesta (el proxy no tiene timeout propio).
  const control = new AbortController();
  const reloj = setTimeout(() => control.abort(), TIEMPO_AGOTADO_MS);
  try {
    const token = obtenerToken();
    const headers: Record<string, string> = { "Content-Type": "application/json" };
    if (token) headers["Authorization"] = `Bearer ${token}`;
    respuesta = await fetch(ruta, {
      headers: { ...headers, ...(opciones?.headers as Record<string, string>) },
      signal: control.signal,
      ...opciones,
    });
  } catch {
    throw new ErrorApi(
      "El servicio no está disponible en este momento. Intente de nuevo más tarde.",
      "api_caida",
    );
  } finally {
    clearTimeout(reloj);
  }

  // 204 No Content: no hay cuerpo que leer.
  if (respuesta.status === 204) {
    return undefined as T;
  }

  const cuerpo = await respuesta.json().catch(() => null);

  if (!respuesta.ok) {
    if (respuesta.status === 401) {
      limpiarToken();
      window.dispatchEvent(new CustomEvent("sesion:expirada"));
    }
    const detalles = (cuerpo as { detalles?: Detalle[] })?.detalles;
    if (Array.isArray(detalles) && detalles.length > 0) {
      throw new ErrorDetallado(detalles);
    }
    const mensaje = (cuerpo as { mensaje?: string })?.mensaje;
    throw new ErrorApi(
      mensaje ?? "No se pudo completar la solicitud. Revise los datos e intente de nuevo.",
      (cuerpo as { error?: string })?.error ?? "error",
    );
  }

  return cuerpo as T;
}

export type { RespuestaPagina };