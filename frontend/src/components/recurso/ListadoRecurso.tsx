// Listado de un recurso: consume el estado del hook useListado y lo pinta.
// Pura presentación — no hace fetch, no decide la navegación; los callbacks
// los inyecta el contenedor (Dependency Inversion).

import { Aviso } from "../comun/Aviso";
import { TablaDatos } from "../comun/TablaDatos";
import type { EstadoListado, DefinicionRecurso, Registro } from "../../modelos/recurso";

interface Props {
  def: DefinicionRecurso;
  datos: Registro[];
  total: number;
  estado: EstadoListado;
  error: string | null;
  onNuevo: () => void;
  onEditar: (fila: Registro) => void;
  onRetirar: (fila: Registro) => void;
  onDetalle?: (fila: Registro) => void;
  claveFila?: (fila: Registro) => string;
}

export function ListadoRecurso({ def, datos, total, estado, error, onNuevo, onEditar, onRetirar, onDetalle, claveFila }: Props) {
  if (estado === "error") {
    return <Aviso tipo="error">{error}</Aviso>;
  }

  if (estado === "cargando") {
    return <p>Cargando…</p>;
  }

  return (
    <>
      <p className="totales">
        {total} registro{total === 1 ? "" : "s"} activo{total === 1 ? "" : "s"}
      </p>

      <TablaDatos
        columnas={def.campos}
        datos={datos}
        campoClave={def.campoClave}
        claveFila={claveFila}
        renderAcciones={(fila) => (
          <>
            {onDetalle && (
              <>
                <button type="button" onClick={() => onDetalle(fila)}>
                  Detalle
                </button>{" "}
              </>
            )}
            {def.permiteEditar !== false && (
              <>
                <button type="button" onClick={() => onEditar(fila)}>
                  Editar
                </button>{" "}
              </>
            )}
            <button type="button" onClick={() => onRetirar(fila)}>
              Retirar
            </button>
          </>
        )}
      />

      <button type="button" onClick={onNuevo}>
        + Nuevo
      </button>
    </>
  );
}