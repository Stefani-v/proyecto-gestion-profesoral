// Un solo campo del formulario: etiqueta + input (o select) + error 422.
// No sabe qué recurso es (Single Responsibility): recibe el Campo y el valor.

import { useEffect, useState } from "react";
import type { Campo } from "../../modelos/recurso";
import { obtenerOpciones, type Opcion } from "../../services/opciones";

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
  const [dinamicas, setDinamicas] = useState<Opcion[]>([]);

  useEffect(() => {
    if (!campo.relacion) return;

    let vigente = true;
    obtenerOpciones(campo.relacion)
      .then((opciones) => {
        if (vigente) setDinamicas(opciones);
      })
      .catch(() => {
        if (vigente) setDinamicas([]);
      });

    return () => {
      vigente = false;
    };
  }, [campo.relacion]);

  const opciones: Opcion[] = campo.opciones
    ? campo.opciones.map((o) => ({ clave: o, etiqueta: o }))
    : dinamicas;
  const esSelect = Boolean(campo.opciones || campo.relacion);

  return (
    <label className={error ? "error" : ""}>
      {campo.etiqueta}
      {campo.obligatorio && " *"}
      {esSelect ? (
        <select value={valor} disabled={deshabilitado} onChange={(e) => onChange(e.target.value)}>
          <option value="">{campo.relacion && !campo.obligatorio ? "(ninguna)" : "—"}</option>
          {opciones.map((o) => (
            <option key={o.clave} value={o.clave}>
              {o.etiqueta}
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