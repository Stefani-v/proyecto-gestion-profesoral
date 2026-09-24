// Contenedor (Smart Component) de una pestaña: decide QUÉ se muestra.
//   · lista → formulario (nuevo/editar) → vuelve a lista y recarga.
//   · retirar: confirma con el usuario antes de llamar a la API.
// La lógica de dominio (fetch de la API) NO vive aquí: se delega en
// useListado y en api/recursos (Dependency Inversion).

import { useState } from "react";
import { crear, reemplazar, retirar } from "../services/recursos";
import { useListado } from "../hooks/useListado";
import { ListadoRecurso } from "../components/recursos/ListadoRecurso";
import { FormularioRecurso } from "../components/recursos/FormularioRecurso";
import type { DefinicionRecurso, Registro } from "../modelos/recurso";

type Modo = "lista" | "crear" | "editar";

interface Props {
  def: DefinicionRecurso;
}

export function VistaRecurso({ def }: Props) {
  const [modo, setModo] = useState<Modo>("lista");
  const [editando, setEditando] = useState<Registro | null>(null);
  const listado = useListado(def);

  function abrirNuevo() {
    setEditando(null);
    setModo("crear");
  }

  function abrirEdicion(fila: Registro) {
    setEditando(fila);
    setModo("editar");
  }

  function volver() {
    setModo("lista");
    void listado.cargar();
  }

  async function guardar(cuerpo: Registro) {
    if (modo === "editar" && editando) {
      const clave = String(editando[def.campoClave]);
      await reemplazar(def, clave, cuerpo);
    } else {
      await crear(def, cuerpo);
    }
  }

  async function confirmarRetiro(fila: Registro) {
    const clave = String(fila[def.campoClave]);
    if (!window.confirm(`¿Retirar "${clave}"?`)) return;
    await retirar(def, clave);
    void listado.cargar();
  }

  if (modo === "crear" || modo === "editar") {
    return (
      <FormularioRecurso
        def={def}
        editando={modo === "editar" ? editando : null}
        onEnviar={guardar}
        onGuardado={volver}
        onCancelar={volver}
      />
    );
  }

  return (
    <ListadoRecurso
      def={def}
      datos={listado.datos}
      total={listado.total}
      estado={listado.estado}
      error={listado.error}
      onNuevo={abrirNuevo}
      onEditar={abrirEdicion}
      onRetirar={confirmarRetiro}
    />
  );
}