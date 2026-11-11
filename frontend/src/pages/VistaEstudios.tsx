// Vista de las cuatro tablas de Santiago: estudios realizados, apoyos,
// becas y áreas del estudio. Cada pestaña reutiliza la configuración de
// `recursos-santiago.ts`; el detalle uno a uno vive en `DetalleEstudio`.
//
// La tabla puente `estudio_ac` no muestra «Editar»: su API no expone PUT/PATCH
// (responde 405), tal como fija 6_contracts.md.

import { useCallback, useEffect, useState } from "react";
import {
  recursosSantiago,
  type CampoEstudios,
  type RecursoEstudios,
} from "../config/recursos-santiago";
import {
  crearApoyo,
  crearBeca,
  crearEstudio,
  crearEstudioAc,
  listarApoyos,
  listarBecas,
  listarEstudios,
  listarEstudiosArea,
  reemplazarApoyo,
  reemplazarBeca,
  reemplazarEstudio,
  retirarApoyo,
  retirarBeca,
  retirarEstudio,
  retirarEstudioAc,
} from "../services/estudios";
import { erroresPorCampo, mensajeError } from "../services/errores";
import { Aviso } from "../components/comun/Aviso";
import { DetalleEstudio } from "../components/estudios/DetalleEstudio";
import {
  armarCuerpo,
  FormularioEntidad,
  valoresIniciales,
  type ValoresFormulario,
} from "../components/estudios/FormularioEntidad";

type Modo = "lista" | "crear" | "editar";
type Fila = Record<string, unknown>;

export function VistaEstudios() {
  const [clave, setClave] = useState(recursosSantiago[0].clave);
  const recurso = recursosSantiago.find((r) => r.clave === clave)!;

  const [datos, setDatos] = useState<Fila[]>([]);
  const [cargando, setCargando] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const [modo, setModo] = useState<Modo>("lista");
  const [filaEditada, setFilaEditada] = useState<Fila | null>(null);
  const [valores, setValores] = useState<ValoresFormulario>({});
  const [errores, setErrores] = useState<Record<string, string>>({});
  const [aviso, setAviso] = useState<string | null>(null);
  const [enviando, setEnviando] = useState(false);
  const [detalleId, setDetalleId] = useState<number | null>(null);

  const cargar = useCallback(async (seccion: string) => {
    setCargando(true);
    setError(null);
    try {
      setDatos(await listarSeccion(seccion));
    } catch (e) {
      setError(mensajeError(e));
    } finally {
      setCargando(false);
    }
  }, []);

  useEffect(() => {
    void cargar(clave);
  }, [clave, cargar]);

  function cambiarSeccion(nueva: string) {
    setClave(nueva);
    setModo("lista");
    setFilaEditada(null);
    setDetalleId(null);
    setAviso(null);
    setErrores({});
  }

  function abrirNuevo() {
    setFilaEditada(null);
    setValores(valoresIniciales(recurso.formulario, null));
    setErrores({});
    setAviso(null);
    setModo("crear");
  }

  function abrirEdicion(fila: Fila) {
    setFilaEditada(fila);
    setValores(valoresIniciales(recurso.formulario, fila));
    setErrores({});
    setAviso(null);
    setModo("editar");
  }

  async function guardar() {
    const campos = camposDelFormulario(recurso, modo);
    const cuerpo = armarCuerpo(campos, valores);

    setEnviando(true);
    setErrores({});
    setAviso(null);
    try {
      if (modo === "editar" && filaEditada) {
        await actualizarFila(recurso, filaEditada, cuerpo);
      } else {
        await crearFila(recurso, cuerpo);
      }
      setModo("lista");
      setFilaEditada(null);
      await cargar(clave);
    } catch (e) {
      setErrores(erroresPorCampo(e));
      setAviso(mensajeError(e));
    } finally {
      setEnviando(false);
    }
  }

  async function retirar(fila: Fila) {
    if (!window.confirm(`¿Retirar "${etiquetaFila(recurso, fila)}"?`)) return;
    setAviso(null);
    try {
      await retirarFila(recurso, fila);
      await cargar(clave);
    } catch (e) {
      setAviso(mensajeError(e));
    }
  }

  if (detalleId !== null) {
    return (
      <DetalleEstudio
        estudioId={detalleId}
        onCerrar={() => {
          setDetalleId(null);
          void cargar(clave);
        }}
        onCambio={() => void cargar(clave)}
      />
    );
  }

  return (
    <section className="vista-estudios">
      <nav className="pestanas pestanas-secundarias">
        {recursosSantiago.map((r) => (
          <button
            key={r.clave}
            className={r.clave === clave ? "activa" : ""}
            onClick={() => cambiarSeccion(r.clave)}
          >
            {r.titulo}
          </button>
        ))}
      </nav>

      {modo !== "lista" ? (
        <FormularioEntidad
          titulo={`${modo === "crear" ? "Nuevo" : "Editar"} — ${recurso.titulo}`}
          campos={camposDelFormulario(recurso, modo)}
          valores={valores}
          errores={errores}
          aviso={aviso}
          enviando={enviando}
          onCambiar={(nombre, valor) =>
            setValores((previos) => ({ ...previos, [nombre]: valor }))
          }
          onEnviar={() => void guardar()}
          onCancelar={() => setModo("lista")}
        />
      ) : (
        <>
          {aviso && <Aviso tipo="error">{aviso}</Aviso>}
          {error && <Aviso tipo="error">{error}</Aviso>}

          {cargando ? (
            <p>Cargando…</p>
          ) : datos.length === 0 ? (
            <p className="texto-vacio">No hay registros activos.</p>
          ) : (
            <TablaSeccion
              recurso={recurso}
              datos={datos}
              onDetalle={setDetalleId}
              onEditar={abrirEdicion}
              onRetirar={retirar}
            />
          )}

          <button type="button" onClick={abrirNuevo}>
            {recurso.clave === "areas" ? "+ Asignar área" : "+ Nuevo"}
          </button>
        </>
      )}
    </section>
  );
}

interface PropsTabla {
  recurso: RecursoEstudios;
  datos: Fila[];
  onDetalle: (id: number) => void;
  onEditar: (fila: Fila) => void;
  onRetirar: (fila: Fila) => void;
}

function TablaSeccion({ recurso, datos, onDetalle, onEditar, onRetirar }: PropsTabla) {
  return (
    <>
      <p className="totales">
        {datos.length} registro{datos.length === 1 ? "" : "s"} activo
        {datos.length === 1 ? "" : "s"}
      </p>

      <table className="tabla-datos">
        <thead>
          <tr>
            {recurso.campos.map((campo) => (
              <th key={campo.nombre}>{campo.etiqueta}</th>
            ))}
            <th>Acciones</th>
          </tr>
        </thead>
        <tbody>
          {datos.map((fila) => (
            <tr key={claveFila(recurso, fila)}>
              {recurso.campos.map((campo) => (
                <td key={campo.nombre}>{textoCelda(campo, fila[campo.nombre])}</td>
              ))}
              <td>
                {recurso.clave === "estudios" && (
                  <>
                    <button
                      type="button"
                      onClick={() => onDetalle(Number(fila[recurso.campoClave]))}
                    >
                      Detalle
                    </button>{" "}
                  </>
                )}
                {recurso.permiteEditar && (
                  <>
                    <button type="button" onClick={() => onEditar(fila)}>
                      Editar
                    </button>{" "}
                  </>
                )}
                <button type="button" onClick={() => onRetirar(fila)}>
                  Retirar
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </>
  );
}

// ---------- operaciones por sección ----------

async function listarSeccion(clave: string): Promise<Fila[]> {
  switch (clave) {
    case "estudios":
      return (await listarEstudios()).map((fila) => ({ ...fila }));
    case "apoyos":
      return (await listarApoyos()).map((fila) => ({ ...fila }));
    case "becas":
      return (await listarBecas()).map((fila) => ({ ...fila }));
    case "areas":
      return (await listarEstudiosArea()).map((fila) => ({ ...fila }));
    default:
      return [];
  }
}

async function crearFila(recurso: RecursoEstudios, cuerpo: Fila) {
  switch (recurso.clave) {
    case "estudios":
      await crearEstudio(cuerpo);
      return;
    case "apoyos":
      await crearApoyo(cuerpo);
      return;
    case "becas":
      await crearBeca(cuerpo);
      return;
    case "areas":
      await crearEstudioAc(cuerpo);
      return;
  }
}

async function actualizarFila(recurso: RecursoEstudios, fila: Fila, cuerpo: Fila) {
  switch (recurso.clave) {
    case "estudios":
      await reemplazarEstudio(Number(fila.id), cuerpo);
      return;
    case "apoyos":
      await reemplazarApoyo(Number(fila.estudios), cuerpo);
      return;
    case "becas":
      await reemplazarBeca(Number(fila.estudios), cuerpo);
      return;
  }
}

async function retirarFila(recurso: RecursoEstudios, fila: Fila) {
  switch (recurso.clave) {
    case "estudios":
      await retirarEstudio(Number(fila.id));
      return;
    case "apoyos":
      await retirarApoyo(Number(fila.estudios));
      return;
    case "becas":
      await retirarBeca(Number(fila.estudios));
      return;
    case "areas":
      await retirarEstudioAc(
        Number(fila.estudio),
        String(fila.areaConocimiento),
      );
      return;
  }
}

// ---------- presentación ----------

function camposDelFormulario(recurso: RecursoEstudios, modo: Modo): CampoEstudios[] {
  // Al editar, la clave va en la URL: no se envía en el cuerpo.
  if (modo === "editar") {
    return recurso.formulario.filter((campo) => campo.nombre !== recurso.campoClave);
  }
  return recurso.formulario;
}

function textoCelda(campo: CampoEstudios, valor: unknown): string {
  if (valor === null || valor === undefined || valor === "") return "—";
  if (campo.tipo === "booleano") return valor === true ? "Sí" : "No";
  return String(valor);
}

function claveFila(recurso: RecursoEstudios, fila: Fila): string {
  if (recurso.clave === "areas") {
    return `${String(fila.estudio)}-${String(fila.areaConocimiento)}`;
  }
  return String(fila[recurso.campoClave]);
}

function etiquetaFila(recurso: RecursoEstudios, fila: Fila): string {
  if (recurso.clave === "estudios") {
    return String(fila.titulo);
  }
  if (recurso.clave === "areas") {
    return `${String(fila.estudio)} / ${String(fila.areaConocimiento)}`;
  }
  return String(fila.estudios);
}
