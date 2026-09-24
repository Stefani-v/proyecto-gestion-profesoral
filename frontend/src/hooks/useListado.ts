// Hook que encapsula el ciclo de vida de un listado: cargando → o lista o
// error → recargar. El componente de UI no decide cuándo ni cómo se pide:
// llama a cargar() y lee el estado (Single Responsibility).

import { useCallback, useEffect, useState } from "react";
import { listar } from "../services/recursos";
import { ErrorApi } from "../services/api";
import type { DefinicionRecurso, EstadoListado, Registro } from "../modelos/recurso";

export function useListado(def: DefinicionRecurso) {
  const [datos, setDatos] = useState<Registro[]>([]);
  const [total, setTotal] = useState(0);
  const [estado, setEstado] = useState<EstadoListado>("cargando");
  const [error, setError] = useState<string | null>(null);

  const cargar = useCallback(async () => {
    setEstado("cargando");
    setError(null);
    try {
      const pagina = await listar(def);
      setDatos(pagina.datos);
      setTotal(pagina.total);
      setEstado("lista");
    } catch (e) {
      setError(e instanceof ErrorApi ? e.message : "Error inesperado.");
      setEstado("error");
    }
  }, [def]);

  useEffect(() => {
    void cargar();
  }, [cargar]);

  return { datos, total, estado, error, cargar };
}