// Formulario de alta/edición de un recurso. Responsabilidades:
//   1. Estado de los valores y del envío.
//   2. Convertir el 422 (ErrorDetallado) en errores junto a cada campo.
// No decide qué operación ejecutar: recibe `onEnviar(body)`. Al terminar
// con éxito avisa con `onGuardado` (lo cierra el contenedor).

import { FormEvent, useEffect, useState } from "react";
import { ErrorApi, ErrorDetallado } from "../../services/api";
import { CampoFormulario } from "../comun/CampoFormulario";
import { Aviso } from "../comun/Aviso";
import type { DefinicionRecurso, Registro } from "../../modelos/recurso";

interface Props {
  def: DefinicionRecurso;
  editando: Registro | null; // null = alta
  onEnviar: (cuerpo: Registro) => Promise<void>;
  onGuardado: () => void;
  onCancelar: () => void;
}

export function FormularioRecurso({ def, editando, onEnviar, onGuardado, onCancelar }: Props) {
  const esNuevo = editando === null;
  const campos = esNuevo ? def.formCrear : def.formEditar;

  const [valores, setValores] = useState<Record<string, string>>({});
  const [errores, setErrores] = useState<Record<string, string>>({});
  const [aviso, setAviso] = useState<string | null>(null);
  const [enviando, setEnviando] = useState(false);

  // Al abrir (nuevo o edición) sembramos el estado inicial desde el registro.
  useEffect(() => {
    const inicial: Record<string, string> = {};
    for (const c of campos) {
      const v = editando?.[c.nombre];
      inicial[c.nombre] = v === null || v === undefined ? "" : String(v);
    }
    setValores(inicial);
    setErrores({});
    setAviso(null);
  }, [def, editando]);

  async function enviar(ev: FormEvent) {
    ev.preventDefault();
    setEnviando(true);
    setErrores({});
    setAviso(null);
    try {
      await onEnviar(armarCuerpo(def, valores));
      onGuardado();
    } catch (e) {
      mostrarError(e);
    } finally {
      setEnviando(false);
    }
  }

  function mostrarError(e: unknown) {
    if (e instanceof ErrorDetallado) {
      const porCampo: Record<string, string> = {};
      for (const d of e.detalles) porCampo[d.campo] = d.mensaje;
      setErrores(porCampo);
      setAviso("Revise los campos marcados.");
    } else if (e instanceof ErrorApi) {
      setErrores({});
      setAviso(e.message);
    } else {
      setErrores({});
      setAviso("Ocurrió un error inesperado.");
    }
  }

  return (
    <form onSubmit={enviar} className="formulario">
      <h3>
        {esNuevo ? "Nuevo" : "Editar"} — {def.titulo}
      </h3>

      {campos.map((c) => (
        <CampoFormulario
          key={c.nombre}
          campo={c}
          valor={valores[c.nombre] ?? ""}
          deshabilitado={!esNuevo && c.clave && c.tipo !== "libre"}
          error={errores[c.nombre]}
          onChange={(v) => setValores((prev) => ({ ...prev, [c.nombre]: v }))}
        />
      ))}

      {aviso && <Aviso>{aviso}</Aviso>}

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

// Construye el body que espera la API: solo campos con texto, numéricos
// como número, vacíos omitidos (= null del contrato para opcionales).
function armarCuerpo(def: DefinicionRecurso, valores: Record<string, string>): Registro {
  const cuerpo: Registro = {};
  const campos = [...def.formCrear, ...def.formEditar];
  for (const c of campos) {
    const crudo = (valores[c.nombre] ?? "").trim();
    if (crudo === "") {
      // Una FK opcional vacía se envía como null para poder limpiarla.
      if (c.relacion && !c.obligatorio) cuerpo[c.nombre] = null;
      continue;
    }
    cuerpo[c.nombre] = c.tipo === "numero" ? Number(crudo) : crudo;
  }
  return cuerpo;
}