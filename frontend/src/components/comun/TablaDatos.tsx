// Tabla genérica reutilizable: recibe columnas, filas y una función que
// pinta las acciones de cada fila. No sabe qué recurso pinta.
// (Open/Closed: se extiende por props, no modificándola.)

import type { ReactNode } from "react";
import type { Campo, Registro } from "../../modelos/recurso";

interface Props {
  columnas: Campo[];
  datos: Registro[];
  campoClave: string;
  claveFila?: (fila: Registro) => string;
  renderAcciones: (fila: Registro) => ReactNode;
}

function mostrar(v: unknown) {
  if (v === null || v === undefined) return "—";
  return String(v);
}

export function TablaDatos({ columnas, datos, campoClave, claveFila, renderAcciones }: Props) {
  return (
    <table>
      <thead>
        <tr>
          {columnas.map((c) => (
            <th key={c.nombre}>{c.etiqueta}</th>
          ))}
          <th>Acciones</th>
        </tr>
      </thead>
      <tbody>
        {datos.map((fila) => (
          <tr key={claveFila ? claveFila(fila) : String(fila[campoClave])}>
            {columnas.map((c) => (
              <td key={c.nombre}>{mostrar(fila[c.nombre])}</td>
            ))}
            <td>{renderAcciones(fila)}</td>
          </tr>
        ))}
        {datos.length === 0 && (
          <tr>
            <td colSpan={columnas.length + 1}>Sin registros activos.</td>
          </tr>
        )}
      </tbody>
    </table>
  );
}