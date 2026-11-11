// Detalle de un estudio realizado: muestra sus datos y permite crear,
// editar o retirar su apoyo profesional y su beca (relaciones uno a uno).
//
// Es un componente autónomo: recibe el id y habla con el servicio HTTP. El
// contenedor (`VistaEstudios`) solo decide cuándo abrirlo y qué hacer al
// cerrar o al cambiar los datos.

import { useCallback, useEffect, useState } from "react";
import type { CampoEstudios } from "../../config/recursos-santiago";
import { camposApoyo, camposBeca } from "../../config/recursos-santiago";
import type { EstudioRealizadoDetalle } from "../../modelos/estudios";
import {
  crearApoyo,
  crearBeca,
  obtenerEstudio,
  reemplazarApoyo,
  reemplazarBeca,
  retirarApoyo,
  retirarBeca,
} from "../../services/estudios";
import { erroresPorCampo, mensajeError } from "../../services/errores";
import { Aviso } from "../comun/Aviso";
import {
  armarCuerpo,
  FormularioEntidad,
  valoresIniciales,
  type ValoresFormulario,
} from "./FormularioEntidad";

interface Props {
  estudioId: number;
  onCerrar: () => void;
  onCambio: () => void;
}

export function DetalleEstudio({ estudioId, onCerrar, onCambio }: Props) {
  const [detalle, setDetalle] = useState<EstudioRealizadoDetalle | null>(null);
  const [cargando, setCargando] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const cargar = useCallback(
    async (mostrarCarga = true) => {
      if (mostrarCarga) setCargando(true);
      setError(null);
      try {
        setDetalle(await obtenerEstudio(estudioId));
      } catch (e) {
        setError(mensajeError(e));
      } finally {
        setCargando(false);
      }
    },
    [estudioId],
  );

  useEffect(() => {
    void cargar();
  }, [cargar]);

  async function refrescar() {
    await cargar(false);
    onCambio();
  }

  if (cargando) {
    return <p>Cargando estudio…</p>;
  }

  if (error || !detalle) {
    return (
      <>
        <Aviso tipo="error">{error ?? "No se encontró el estudio."}</Aviso>
        <button type="button" onClick={onCerrar}>
          Volver
        </button>
      </>
    );
  }

  return (
    <section className="detalle-estudio">
      <div className="detalle-cabecera">
        <div>
          <h2>
            Estudio #{detalle.id} — {detalle.titulo}
          </h2>
          <p>
            {detalle.universidad} · {detalle.fecha} · {detalle.tipo} · Docente{" "}
            {detalle.docente}
          </p>
        </div>
        <button type="button" onClick={onCerrar}>
          Volver al listado
        </button>
      </div>

      <SeccionUnoAUno
        titulo="Apoyo profesional"
        campos={camposApoyo}
        registro={detalle.apoyoProfesoral}
        textoVacio="Este estudio no tiene apoyo profesional registrado."
        onGuardar={async (cuerpo) => {
          if (detalle.apoyoProfesoral) {
            await reemplazarApoyo(estudioId, cuerpo);
          } else {
            await crearApoyo({ ...cuerpo, estudios: estudioId });
          }
          await refrescar();
        }}
        onRetirar={async () => {
          await retirarApoyo(estudioId);
          await refrescar();
        }}
      />

      <SeccionUnoAUno
        titulo="Beca"
        campos={camposBeca}
        registro={detalle.beca}
        textoVacio="Este estudio no tiene beca registrada."
        onGuardar={async (cuerpo) => {
          if (detalle.beca) {
            await reemplazarBeca(estudioId, cuerpo);
          } else {
            await crearBeca({ ...cuerpo, estudios: estudioId });
          }
          await refrescar();
        }}
        onRetirar={async () => {
          await retirarBeca(estudioId);
          await refrescar();
        }}
      />
    </section>
  );
}

interface PropsSeccion<T extends object> {
  titulo: string;
  campos: CampoEstudios[];
  registro: T | null;
  textoVacio: string;
  onGuardar: (cuerpo: Record<string, unknown>) => Promise<void>;
  onRetirar: () => Promise<void>;
}

// Una relación uno a uno (apoyo o beca): si no existe, solo muestra el alta;
// si existe, muestra el formulario de edición y el botón de retiro.
function SeccionUnoAUno<T extends object>({
  titulo,
  campos,
  registro,
  textoVacio,
  onGuardar,
  onRetirar,
}: PropsSeccion<T>) {
  const fila = registro as Record<string, unknown> | null;
  const [valores, setValores] = useState<ValoresFormulario>(() =>
    valoresIniciales(campos, fila),
  );
  const [errores, setErrores] = useState<Record<string, string>>({});
  const [aviso, setAviso] = useState<string | null>(null);
  const [enviando, setEnviando] = useState(false);

  // Cuando el detalle se recarga, el formulario vuelve a reflejar la base.
  useEffect(() => {
    setValores(valoresIniciales(campos, fila));
    setErrores({});
    setAviso(null);
    // `fila` cambia de identidad en cada recarga; los campos son constantes.
  }, [campos, registro]);

  async function enviar() {
    setEnviando(true);
    setErrores({});
    setAviso(null);
    try {
      await onGuardar(armarCuerpo(campos, valores));
    } catch (e) {
      setErrores(erroresPorCampo(e));
      setAviso(mensajeError(e));
    } finally {
      setEnviando(false);
    }
  }

  async function retirar() {
    if (!window.confirm(`¿Retirar ${titulo.toLowerCase()}?`)) return;
    setErrores({});
    setAviso(null);
    try {
      await onRetirar();
    } catch (e) {
      setAviso(mensajeError(e));
    }
  }

  return (
    <article className="seccion-uno-a-uno">
      <h3>{titulo}</h3>
      {registro === null && <p className="texto-vacio">{textoVacio}</p>}

      <FormularioEntidad
        titulo={registro === null ? `Agregar ${titulo.toLowerCase()}` : `Editar ${titulo.toLowerCase()}`}
        campos={campos}
        valores={valores}
        errores={errores}
        aviso={aviso}
        enviando={enviando}
        onCambiar={(nombre, valor) =>
          setValores((previos) => ({ ...previos, [nombre]: valor }))
        }
        onEnviar={() => void enviar()}
        onCancelar={() => setValores(valoresIniciales(campos, fila))}
      />

      {registro !== null && (
        <button type="button" className="peligro" onClick={() => void retirar()}>
          Retirar {titulo.toLowerCase()}
        </button>
      )}
    </article>
  );
}
