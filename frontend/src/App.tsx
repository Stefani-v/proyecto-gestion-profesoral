import { useState } from "react";
import { recursos } from "./config/recursos";
import { VistaRecurso } from "./pages/VistaRecurso";

// Historia 10: cinco pestañas (una por tabla), cada una con su listado +
// formulario + errores 422 junto al campo + aviso cuando la API cae.
export function App() {
  const [activa, setActiva] = useState(0);

  return (
    <main>
      <h1>Gestión Profesoral — v1</h1>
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
      </nav>
      <VistaRecurso def={recursos[activa]} />
    </main>
  );
}