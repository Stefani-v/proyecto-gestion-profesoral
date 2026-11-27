import { pedirJson } from "./api";
import { guardarToken, limpiarToken } from "./sesion";

export interface UsuarioYo {
  id: number;
  username: string;
  email: string;
  nombreCompleto: string | null;
}

export interface Yo {
  usuario: UsuarioYo;
  roles: string[];
  permisos: string[];
}

export interface LoginRespuesta {
  token: string;
  expiraEn: string;
  usuario: UsuarioYo;
}

export async function login(username: string, password: string): Promise<LoginRespuesta> {
  const r = await pedirJson<LoginRespuesta>("/api/login", {
    method: "POST",
    body: JSON.stringify({ username, password }),
  });
  guardarToken(r.token);
  return r;
}

export async function yo(): Promise<Yo> {
  return pedirJson<Yo>("/api/yo");
}

export function logout(): void {
  limpiarToken();
}
