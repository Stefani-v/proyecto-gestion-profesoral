// Contenedor (Smart Component) de una pestaña
import { useState } from "react";
import { crear, reemplazar, retirar, construirRutaClave } from "../services/recursos";
import { useListado } from "./useListado";
import { ListadoRecurso } from "../components/recurso/ListadoRecurso";
import { FormularioRecurso } from "../components/recurso/FormularioRecurso";
import { DetalleDocente } from "../components/estudios/DetalleDocente";
import type { DefinicionRecurso, Registro } from "../modelos/recurso";

type Modo = "lista" | "crear" | "editar";

interface Props {
  def: DefinicionRecurso;
}

export function VistaRecurso({ def }: Props) {
  const [modo, setModo] = useState<Modo>("lista");
  const [editando, setEditando] = useState<Registro | null>(null);
  const [detalleCedula, setDetalleCedula] = useState<number | null>(null);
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
      const clave = construirRutaClave(def, editando);
      await reemplazar(def, clave, { ...editando, ...cuerpo });
    } else {
      await crear(def, cuerpo);
    }
  }

  async function confirmarRetiro(fila: Registro) {
    const clave = construirRutaClave(def, fila);
    if (!window.confirm(`¿Retirar "${clave}"?`)) return;
    await retirar(def, clave, fila);
    void listado.cargar();
  }

  if (detalleCedula !== null) {
    return (
      <DetalleDocente
        cedula={detalleCedula}
        onCerrar={() => {
          setDetalleCedula(null);
          void listado.cargar();
        }}
        onCambio={() => void listado.cargar()}
      />
    );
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
      onDetalle={def.ruta === "docentes" ? (fila) => setDetalleCedula(Number(fila.cedula)) : undefined}
      claveFila={(fila) => construirRutaClave(def, fila)}
    />
  );
}