import { useEffect, useState } from "react";
import { recursos } from "./config/recursos";
import { VistaRecurso } from "./pages/VistaRecurso";
import { VistaEstudios } from "./pages/VistaEstudios";
import { VistaUsuarios } from "./pages/VistaUsuarios";
import { VistaRoles } from "./pages/VistaRoles";
import { Login } from "./pages/Login";
import { login, logout, yo, type Yo } from "./services/autenticacion";
import { obtenerToken, limpiarToken } from "./services/sesion";

type Vista = { key: string; titulo: string; render: () => JSX.Element };

export function App() {
  const [sesion, setSesion] = useState<Yo | null>(null);
  const [cargando, setCargando] = useState(true);
  const [activa, setActiva] = useState(0);

  // Intentar restaurar la sesion al montar.
  useEffect(() => {
    const token = obtenerToken();
    if (!token) {
      setCargando(false);
      return;
    }
    yo()
      .then((s) => {
        setSesion(s);
        setCargando(false);
      })
      .catch(() => {
        limpiarToken();
        setCargando(false);
      });
  }, []);

  // Si la API responde 401, la sesion se invalida.
  useEffect(() => {
    const handler = () => setSesion(null);
    window.addEventListener("sesion:expirada", handler);
    return () => window.removeEventListener("sesion:expirada", handler);
  }, []);

  if (cargando) {
    return (
      <main>
        <p>Cargando…</p>
      </main>
    );
  }

  if (!sesion) {
    return (
      <Login
        onLogin={async (username, password) => {
          await login(username, password);
          const s = await yo();
          setSesion(s);
          setActiva(0);
        }}
      />
    );
  }

  const permisos = sesion.permisos;
  const tiene = (p: string) => permisos.includes(p);

  // Pestañas filtradas por permiso (el menu se arma con /api/yo).
  const vistas: Vista[] = [];

  for (const r of recursos) {
    if (!tiene(`interfaz.${r.ruta}`)) continue;
    vistas.push({
      key: r.ruta,
      titulo: r.titulo,
      render: () => <VistaRecurso def={r} />,
    });
  }

  if (tiene("interfaz.estudios-realizados")) {
    vistas.push({
      key: "estudios",
      titulo: "Estudios",
      render: () => <VistaEstudios />,
    });
  }

  if (tiene("interfaz.usuarios")) {
    vistas.push({
      key: "usuarios",
      titulo: "Usuarios",
      render: () => <VistaUsuarios />,
    });
  }

  if (tiene("interfaz.roles")) {
    vistas.push({
      key: "roles",
      titulo: "Roles",
      render: () => <VistaRoles />,
    });
  }

  // Si no hay ninguna vista habilitada, se muestra un aviso y la opcion de salir.
  if (vistas.length === 0) {
    return (
      <main>
        <p>Su usuario no tiene pantallas habilitadas.</p>
        <button
          type="button"
          onClick={() => {
            logout();
            setSesion(null);
          }}
        >
          Salir
        </button>
      </main>
    );
  }

  if (activa >= vistas.length) setActiva(0);

  return (
    <main>
      <header className="barra-superior">
        <h1>Gestión Profesoral — v3</h1>
        <span className="usuario-actual">{sesion.usuario.username}</span>
        <button
          type="button"
          onClick={() => {
            logout();
            setSesion(null);
          }}
        >
          Salir
        </button>
      </header>
      <nav className="pestanas">
        {vistas.map((v, i) => (
          <button
            key={v.key}
            className={i === activa ? "activa" : ""}
            onClick={() => setActiva(i)}
          >
            {v.titulo}
          </button>
        ))}
      </nav>
      {vistas[activa].render()}
    </main>
  );
}
