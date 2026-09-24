// Mensaje global de la vista: aviso (info/advertencia) o error (API caída,
// fallo de carga). Reutilizable y sin lógica.

import type { ReactNode } from "react";

interface Props {
  tipo?: "aviso" | "error";
  children: ReactNode;
}

export function Aviso({ tipo = "aviso", children }: Props) {
  const clase = tipo === "error" ? "aviso aviso-fallo" : "aviso";
  return <p className={clase}>{children}</p>;
}