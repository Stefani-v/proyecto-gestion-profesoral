// Almacenamiento de la sesion en sessionStorage (se pierde al cerrar la pestaña).
const CLAVE = "token";

export function obtenerToken(): string | null {
  return sessionStorage.getItem(CLAVE);
}

export function guardarToken(token: string): void {
  sessionStorage.setItem(CLAVE, token);
}

export function limpiarToken(): void {
  sessionStorage.removeItem(CLAVE);
}

export function estaAutenticado(): boolean {
  return obtenerToken() !== null;
}
