// Formulario reutilizable para las cuatro tablas de Santiago.
// Es presentación pura: recibe los campos, los valores y los callbacks; no
// conoce la API ni decide qué operación se ejecuta.
//
// Los booleanos (`insAcreditada`, `conApoyo`) se pintan como checkbox para
// enviar `true`/`false` reales y no el texto "true"/"false".

import { FormEvent, useEffect, useState } from "react";
import type { CampoEstudios } from "../../config/recursos-santiago";
import { Aviso } from "../comun/Aviso";
import { obtenerOpciones, type Opcion } from "../../services/opciones";

export type ValoresFormulario = Record<string, string | boolean>;

interface Props {
  titulo: string;
  campos: CampoEstudios[];
  valores: ValoresFormulario;
  errores: Record<string, string>;
  aviso: string | null;
  enviando: boolean;
  onCambiar: (nombre: string, valor: string | boolean) => void;
  onEnviar: () => void;
  onCancelar: () => void;
}

export function FormularioEntidad({
  titulo,
  campos,
  valores,
  errores,
  aviso,
  enviando,
  onCambiar,
  onEnviar,
  onCancelar,
}: Props) {
  function enviar(ev: FormEvent) {
    ev.preventDefault();
    onEnviar();
  }

  return (
    <form onSubmit={enviar} className="formulario">
      <h3>{titulo}</h3>

      {campos.map((campo) => (
        <CampoEntidad
          key={campo.nombre}
          campo={campo}
          valor={valores[campo.nombre]}
          error={errores[campo.nombre]}
          onCambiar={(valor) => onCambiar(campo.nombre, valor)}
        />
      ))}

      {aviso && <Aviso tipo="error">{aviso}</Aviso>}

      <div className="acciones">
        <button type="submit" disabled={enviando}>
          {enviando ? "Guardando…" : "Guardar"}
        </button>
        <button type="button" onClick={onCancelar}>
          Cancelar
        </button>
      </div>
    </form>
  );
}

interface PropsCampo {
  campo: CampoEstudios;
  valor: string | boolean | undefined;
  error?: string;
  onCambiar: (valor: string | boolean) => void;
}

function CampoEntidad({ campo, valor, error, onCambiar }: PropsCampo) {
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

  if (campo.tipo === "booleano") {
    return (
      <label className={error ? "error" : ""}>
        <input
          type="checkbox"
          checked={valor === true}
          onChange={(ev) => onCambiar(ev.target.checked)}
        />{" "}
        {campo.etiqueta}
        {campo.obligatorio && " *"}
        {error && <span className="mensaje-error">{error}</span>}
      </label>
    );
  }

  const texto = typeof valor === "string" ? valor : "";
  const opciones: Opcion[] = campo.opciones
    ? campo.opciones.map((opcion) => ({ clave: opcion, etiqueta: opcion }))
    : dinamicas;
  const esSelect = Boolean(campo.opciones || campo.relacion);

  return (
    <label className={error ? "error" : ""}>
      {campo.etiqueta}
      {campo.obligatorio && " *"}

      {esSelect ? (
        <select value={texto} onChange={(ev) => onCambiar(ev.target.value)}>
          <option value="">{campo.relacion && !campo.obligatorio ? "(ninguna)" : "—"}</option>
          {opciones.map((opcion) => (
            <option key={opcion.clave} value={opcion.clave}>
              {opcion.etiqueta}
            </option>
          ))}
        </select>
      ) : (
        <input
          type={tipoInput(campo.tipo)}
          value={texto}
          onChange={(ev) => onCambiar(ev.target.value)}
        />
      )}

      {error && <span className="mensaje-error">{error}</span>}
    </label>
  );
}

function tipoInput(tipo: CampoEstudios["tipo"]) {
  switch (tipo) {
    case "numero":
      return "number";
    case "fecha":
      return "date";
    default:
      return "text";
  }
}

// Vuelca una fila de la API a los valores del formulario. El checkbox parte
// de `false` cuando la fila no trae el campo (alta).
export function valoresIniciales(
  campos: CampoEstudios[],
  fila: Record<string, unknown> | null = null,
): ValoresFormulario {
  const valores: ValoresFormulario = {};

  for (const campo of campos) {
    const crudo = fila?.[campo.nombre];

    if (campo.tipo === "booleano") {
      valores[campo.nombre] = crudo === true;
    } else {
      valores[campo.nombre] =
        crudo === null || crudo === undefined ? "" : String(crudo);
    }
  }

  return valores;
}

// Construye el cuerpo JSON: los booleanos van como booleanos, los números
// como number y los textos vacíos se omiten (equivale a null en el contrato).
export function armarCuerpo(
  campos: CampoEstudios[],
  valores: ValoresFormulario,
): Record<string, unknown> {
  const cuerpo: Record<string, unknown> = {};

  for (const campo of campos) {
    const valor = valores[campo.nombre];

    if (campo.tipo === "booleano") {
      cuerpo[campo.nombre] = valor === true;
      continue;
    }

    const texto = typeof valor === "string" ? valor.trim() : "";
    if (texto === "") continue;

    cuerpo[campo.nombre] = campo.tipo === "numero" ? Number(texto) : texto;
  }

  return cuerpo;
}
