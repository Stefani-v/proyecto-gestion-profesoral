import { useState } from "react";
import { recursos } from "./config/recursos";
import { VistaRecurso } from "./pages/VistaRecurso";
import { VistaEstudios } from "./pages/VistaEstudios";

// Historia 10: las cinco pestañas de la v1 (regresión), las siete tablas de
// la v2 y la pestaña de los estudios realizados (tablas de Santiago) con su
// detalle de apoyo y beca.
export function App() {
  const [activa, setActiva] = useState(0);

  return (
    <main>
      <h1>Gestión Profesoral — v2</h1>
      <nav className="pestanas">
        {(recursos as any[]).map((r: any, i: number) => (
          <button
            key={r.ruta}
            className={i === activa ? "activa" : ""}
            onClick={() => setActiva(i)}
          >
            {r.titulo}
          </button>
        ))}
        <button
          className={activa === recursos.length ? "activa" : ""}
          onClick={() => setActiva(recursos.length)}
        >
          Estudios
        </button>
      </nav>

      {activa < recursos.length ? (
        <VistaRecurso def={recursos[activa]} />
      ) : (
        <VistaEstudios />
      )}
    </main>
  );
}