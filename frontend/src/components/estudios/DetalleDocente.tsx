// Pantalla de maestro-detalle del docente (C6): muestra estudios, evaluaciones,
// experiencias y reconocimientos en la misma vista y permite agregar varios
// renglones de cada colección en un solo envío al endpoint anidado.

import { useCallback, useEffect, useState } from "react";
import {
  camposEvaluacion,
  camposExperiencia,
  camposReconocimiento,
  recursosSantiago,
  type CampoEstudios,
} from "../../config/recursos-santiago";
import type { DocenteDetalle } from "../../modelos/estudios";
import {
  crearEstudiosLote,
  crearEvaluacionesLote,
  crearExperienciasLote,
  crearReconocimientosLote,
  obtenerDocente,
} from "../../services/estudios";
import { mensajeError } from "../../services/errores";
import { Aviso } from "../comun/Aviso";
import { armarCuerpo, type ValoresFormulario } from "./FormularioEntidad";

interface Props {
  cedula: number;
  onCerrar: () => void;
  onCambio: () => void;
}

type DetalleClave = "estudios" | "evaluaciones" | "experiencias" | "reconocimientos";

const camposEstudio: CampoEstudios[] =
  recursosSantiago.find((r) => r.clave === "estudios")!.formulario.filter(
    (c) => c.nombre !== "docente",
  );

export function DetalleDocente({ cedula, onCerrar, onCambio }: Props) {
  const [detalle, setDetalle] = useState<DocenteDetalle | null>(null);
  const [cargando, setCargando] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [agregando, setAgregando] = useState<DetalleClave | null>(null);

  const cargar = useCallback(async () => {
    setCargando(true);
    setError(null);
    try {
      setDetalle(await obtenerDocente(cedula));
    } catch (e) {
      setError(mensajeError(e));
    } finally {
      setCargando(false);
    }
  }, [cedula]);

  useEffect(() => {
    void cargar();
  }, [cargar]);

  async function guardado() {
    setAgregando(null);
    await cargar();
    onCambio();
  }

  function alternar(clave: DetalleClave) {
    setAgregando((actual) => (actual === clave ? null : clave));
  }

  if (cargando) return <p>Cargando docente…</p>;

  if (error || !detalle) {
    return (
      <>
        <Aviso tipo="error">{error ?? "No se encontró el docente."}</Aviso>
        <button type="button" onClick={onCerrar}>
          Volver
        </button>
      </>
    );
  }

  return (
    <section className="detalle-docente">
      <div className="detalle-cabecera">
        <div>
          <h2>
            {detalle.nombres} {detalle.apellidos}
          </h2>
          <p>
            Cédula {detalle.cedula} · {detalle.cargo} · {detalle.correo} ·{" "}
            {detalle.totalEstudios} estudio(s)
          </p>
        </div>
        <button type="button" onClick={onCerrar}>
          Volver al listado
        </button>
      </div>

      <section>
        <div className="detalle-cabecera">
          <h3>Estudios realizados</h3>
          <button type="button" onClick={() => alternar("estudios")}>
            {agregando === "estudios" ? "Cancelar" : "+ Agregar varios"}
          </button>
        </div>

        {agregando === "estudios" && (
          <LoteCampos
            campos={camposEstudio}
            textoNuevo="+ Otro estudio"
            textoGuardar="Guardar estudios"
            onGuardar={(filas) => crearEstudiosLote(cedula, filas)}
            onGuardado={guardado}
          />
        )}

        <TablaSimple
          columnas={["Título", "Universidad", "Fecha", "Tipo", "Apoyo", "Beca"]}
          filas={detalle.estudiosRealizados.map((e) => [
            e.titulo,
            e.universidad,
            e.fecha,
            e.tipo,
            e.apoyoProfesoral ? e.apoyoProfesoral.institucion : "—",
            e.beca ? e.beca.institucion : "—",
          ])}
          vacio="Sin estudios realizados."
        />
      </section>

      <section>
        <div className="detalle-cabecera">
          <h3>Evaluaciones docente</h3>
          <button type="button" onClick={() => alternar("evaluaciones")}>
            {agregando === "evaluaciones" ? "Cancelar" : "+ Agregar varias"}
          </button>
        </div>

        {agregando === "evaluaciones" && (
          <LoteCampos
            campos={camposEvaluacion}
            textoNuevo="+ Otra evaluación"
            textoGuardar="Guardar evaluaciones"
            onGuardar={(filas) => crearEvaluacionesLote(cedula, filas)}
            onGuardado={guardado}
          />
        )}

        <TablaSimple
          columnas={["Calificación", "Semestre"]}
          filas={detalle.evaluacionesDocente.map((e) => [
            String(e.calificacion),
            e.semestre,
          ])}
          vacio="Sin evaluaciones."
        />
      </section>

      <section>
        <div className="detalle-cabecera">
          <h3>Experiencias</h3>
          <button type="button" onClick={() => alternar("experiencias")}>
            {agregando === "experiencias" ? "Cancelar" : "+ Agregar varias"}
          </button>
        </div>

        {agregando === "experiencias" && (
          <LoteCampos
            campos={camposExperiencia}
            textoNuevo="+ Otra experiencia"
            textoGuardar="Guardar experiencias"
            onGuardar={(filas) => crearExperienciasLote(cedula, filas)}
            onGuardado={guardado}
          />
        )}

        <TablaSimple
          columnas={["Cargo", "Institución", "Tipo", "Inicio", "Fin"]}
          filas={detalle.experiencias.map((e) => [
            e.nombreCargo,
            e.institucion,
            e.tipo,
            e.fechaInicio,
            e.fechaFin ?? "—",
          ])}
          vacio="Sin experiencias."
        />
      </section>

      <section>
        <div className="detalle-cabecera">
          <h3>Reconocimientos</h3>
          <button type="button" onClick={() => alternar("reconocimientos")}>
            {agregando === "reconocimientos" ? "Cancelar" : "+ Agregar varios"}
          </button>
        </div>

        {agregando === "reconocimientos" && (
          <LoteCampos
            campos={camposReconocimiento}
            textoNuevo="+ Otro reconocimiento"
            textoGuardar="Guardar reconocimientos"
            onGuardar={(filas) => crearReconocimientosLote(cedula, filas)}
            onGuardado={guardado}
          />
        )}

        <TablaSimple
          columnas={["Nombre", "Tipo", "Institución", "Fecha", "Ámbito"]}
          filas={detalle.reconocimientos.map((r) => [
            r.nombre,
            r.tipo,
            r.institucion,
            r.fecha,
            r.ambito,
          ])}
          vacio="Sin reconocimientos."
        />
      </section>
    </section>
  );
}

interface PropsLote {
  campos: CampoEstudios[];
  textoNuevo: string;
  textoGuardar: string;
  onGuardar: (filas: Record<string, unknown>[]) => Promise<unknown>;
  onGuardado: () => Promise<void>;
}

function LoteCampos({
  campos,
  textoNuevo,
  textoGuardar,
  onGuardar,
  onGuardado,
}: PropsLote) {
  const [filas, setFilas] = useState<ValoresFormulario[]>([{}]);
  const [aviso, setAviso] = useState<string | null>(null);
  const [enviando, setEnviando] = useState(false);

  function cambiar(indice: number, nombre: string, valor: string | boolean) {
    setFilas((previas) =>
      previas.map((fila, i) => (i === indice ? { ...fila, [nombre]: valor } : fila)),
    );
  }

  async function guardar() {
    const cuerpos = filas.map((fila) => armarCuerpo(campos, fila));
    if (cuerpos.length === 0 || cuerpos.every((c) => Object.keys(c).length === 0)) {
      setAviso("Agregue al menos un renglón.");
      return;
    }

    setEnviando(true);
    setAviso(null);
    try {
      await onGuardar(cuerpos);
      await onGuardado();
    } catch (e) {
      setAviso(mensajeError(e));
    } finally {
      setEnviando(false);
    }
  }

  return (
    <div className="lote-estudios">
      {filas.map((fila, indice) => (
        <fieldset key={indice}>
          <legend>Renglón {indice + 1}</legend>
          {campos.map((campo) => (
            <label key={campo.nombre}>
              {campo.etiqueta}
              {campo.obligatorio && " *"}
              {campo.opciones ? (
                <select
                  value={String(fila[campo.nombre] ?? "")}
                  onChange={(ev) => cambiar(indice, campo.nombre, ev.target.value)}
                >
                  <option value="">—</option>
                  {campo.opciones.map((opcion) => (
                    <option key={opcion} value={opcion}>
                      {opcion}
                    </option>
                  ))}
                </select>
              ) : (
                <input
                  type={tipoInput(campo)}
                  checked={campo.tipo === "booleano" ? fila[campo.nombre] === true : undefined}
                  value={
                    campo.tipo === "booleano" ? undefined : String(fila[campo.nombre] ?? "")
                  }
                  onChange={(ev) =>
                    cambiar(
                      indice,
                      campo.nombre,
                      campo.tipo === "booleano" ? ev.target.checked : ev.target.value,
                    )
                  }
                />
              )}
            </label>
          ))}
          {filas.length > 1 && (
            <button
              type="button"
              onClick={() => setFilas((previas) => previas.filter((_, i) => i !== indice))}
            >
              Quitar
            </button>
          )}
        </fieldset>
      ))}

      {aviso && <Aviso tipo="error">{aviso}</Aviso>}

      <div className="acciones">
        <button type="button" onClick={() => setFilas((previas) => [...previas, {}])}>
          {textoNuevo}
        </button>
        <button type="button" onClick={() => void guardar()} disabled={enviando}>
          {enviando ? "Guardando…" : textoGuardar}
        </button>
      </div>
    </div>
  );
}

function TablaSimple({
  columnas,
  filas,
  vacio,
}: {
  columnas: string[];
  filas: string[][];
  vacio: string;
}) {
  if (filas.length === 0) return <p className="texto-vacio">{vacio}</p>;

  return (
    <table className="tabla-datos">
      <thead>
        <tr>
          {columnas.map((c) => (
            <th key={c}>{c}</th>
          ))}
        </tr>
      </thead>
      <tbody>
        {filas.map((fila, i) => (
          <tr key={i}>
            {fila.map((valor, j) => (
              <td key={j}>{valor}</td>
            ))}
          </tr>
        ))}
      </tbody>
    </table>
  );
}

function tipoInput(campo: CampoEstudios) {
  if (campo.tipo === "booleano") return "checkbox";
  if (campo.tipo === "numero") return "number";
  if (campo.tipo === "fecha") return "date";
  return "text";
}
