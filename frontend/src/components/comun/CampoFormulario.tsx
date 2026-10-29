// Un solo campo del formulario: etiqueta + input (o select) + error 422.
// No sabe qué recurso es (Single Responsibility): recibe el Campo y el valor.

import type { Campo } from "../../modelos/recurso";

interface Props {
  campo: Campo;
  valor: string;
  deshabilitado?: boolean;
  error?: string;
  onChange: (valor: string) => void;
}

function tipoInput(tipo?: Campo["tipo"]) {
  switch (tipo) {
    case "numero":
      return "number";
    case "fecha":
      return "date";
    default:
      return "text";
  }
}

export function CampoFormulario({ campo, valor, deshabilitado, error, onChange }: Props) {
  return (
    <label className={error ? "error" : ""}>
      {campo.etiqueta}
      {campo.obligatorio && " *"}
      {campo.opciones ? (
        <select value={valor} disabled={deshabilitado} onChange={(e) => onChange(e.target.value)}>
          <option value="">—</option>
          {campo.opciones.map((o) => (
            <option key={o} value={o}>
              {o}
            </option>
          ))}
        </select>
      ) : (
        <input
          type={tipoInput(campo.tipo)}
          value={valor}
          disabled={deshabilitado}
          onChange={(e) => onChange(e.target.value)}
        />
      )}
      {error && <span className="mensaje-error">{error}</span>}
    </label>
  );
}