import { useEffect, useState } from "react";
import { pedirJson } from "../services/api";
import { ErrorApi } from "../services/api";

interface Usuario {
  id: number;
  username: string;
  email: string;
  nombreCompleto: string | null;
  fechaCreacion: string;
  roles: string[];
}

interface Rol {
  id: number;
  nombre: string;
  descripcion: string | null;
}

const vacio = { username: "", password: "", email: "", nombreCompleto: "" };

export function VistaUsuarios() {
  const [usuarios, setUsuarios] = useState<Usuario[]>([]);
  const [roles, setRoles] = useState<Rol[]>([]);
  const [cargando, setCargando] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [modo, setModo] = useState<"lista" | "crear" | "editar">("lista");
  const [editando, setEditando] = useState<Usuario | null>(null);
  const [form, setForm] = useState({ ...vacio });
  const [guardando, setGuardando] = useState(false);

  async function cargar() {
    setCargando(true);
    setError(null);
    try {
      const r = await pedirJson<{ datos: Usuario[] }>("/api/usuarios?limite=100");
      setUsuarios(r.datos ?? []);
      const rr = await pedirJson<{ datos: Rol[] }>("/api/roles?limite=100");
      setRoles(rr.datos ?? []);
    } catch (e) {
      setError(e instanceof ErrorApi ? e.message : "Error al cargar.");
    } finally {
      setCargando(false);
    }
  }

  useEffect(() => { void cargar(); }, []);

  function abrirNuevo() {
    setForm({ ...vacio });
    setEditando(null);
    setModo("crear");
  }

  function abrirEdicion(u: Usuario) {
    setForm({ username: u.username, password: "", email: u.email, nombreCompleto: u.nombreCompleto ?? "" });
    setEditando(u);
    setModo("editar");
  }

  function volver() {
    setModo("lista");
    setEditando(null);
    void cargar();
  }

  async function guardar(e: React.FormEvent) {
    e.preventDefault();
    setGuardando(true);
    setError(null);
    try {
      if (modo === "crear") {
        await pedirJson("/api/usuarios", {
          method: "POST",
          body: JSON.stringify({
            username: form.username,
            password: form.password,
            email: form.email,
            nombreCompleto: form.nombreCompleto || null,
          }),
        });
      } else if (editando) {
        await pedirJson(`/api/usuarios/${editando.id}`, {
          method: "PUT",
          body: JSON.stringify({
            username: form.username,
            email: form.email,
            nombreCompleto: form.nombreCompleto || null,
          }),
        });
      }
      volver();
    } catch (e) {
      setError(e instanceof ErrorApi ? e.message : "Error al guardar.");
    } finally {
      setGuardando(false);
    }
  }

  async function retirar(u: Usuario) {
    if (!window.confirm(`¿Retirar a ${u.username}?`)) return;
    try {
      await pedirJson(`/api/usuarios/${u.id}`, { method: "DELETE" });
      void cargar();
    } catch (e) {
      setError(e instanceof ErrorApi ? e.message : "Error al retirar.");
    }
  }

  async function cambiarClave(u: Usuario) {
    const nueva = window.prompt("Nueva contraseña (8 a 72 caracteres):");
    if (!nueva) return;
    try {
      await pedirJson(`/api/usuarios/${u.id}/password`, {
        method: "PUT",
        body: JSON.stringify({ password: nueva }),
      });
      alert("Contraseña actualizada.");
    } catch (e) {
      alert(e instanceof ErrorApi ? e.message : "Error al cambiar la contraseña.");
    }
  }

  async function asignarRol(u: Usuario, rolId: number) {
    try {
      await pedirJson(`/api/usuarios/${u.id}/roles`, {
        method: "POST",
        body: JSON.stringify({ rolId }),
      });
      void cargar();
    } catch (e) {
      alert(e instanceof ErrorApi ? e.message : "Error al asignar el rol.");
    }
  }

  async function quitarRol(u: Usuario, rolId: number) {
    try {
      await pedirJson(`/api/usuarios/${u.id}/roles/${rolId}`, { method: "DELETE" });
      void cargar();
    } catch (e) {
      alert(e instanceof ErrorApi ? e.message : "Error al quitar el rol.");
    }
  }

  if (cargando) return <p>Cargando…</p>;

  if (modo === "crear" || modo === "editar") {
    return (
      <div>
        <h2>{modo === "crear" ? "Nuevo usuario" : "Editar usuario"}</h2>
        {error && <p className="aviso error">{error}</p>}
        <form onSubmit={guardar}>
          <label>
            Usuario
            <input value={form.username} onChange={(e) => setForm({ ...form, username: e.target.value })} />
          </label>
          {modo === "crear" && (
            <label>
              Contraseña
              <input type="password" value={form.password} onChange={(e) => setForm({ ...form, password: e.target.value })} />
            </label>
          )}
          <label>
            Correo
            <input value={form.email} onChange={(e) => setForm({ ...form, email: e.target.value })} />
          </label>
          <label>
            Nombre completo
            <input value={form.nombreCompleto} onChange={(e) => setForm({ ...form, nombreCompleto: e.target.value })} />
          </label>
          <button type="submit" disabled={guardando}>
            {guardando ? "Guardando…" : "Guardar"}
          </button>
          <button type="button" onClick={volver}>
            Cancelar
          </button>
        </form>
      </div>
    );
  }

  return (
    <div>
      <h2>Usuarios</h2>
      {error && <p className="aviso error">{error}</p>}
      <button type="button" onClick={abrirNuevo}>
        + Nuevo usuario
      </button>
      <table>
        <thead>
          <tr>
            <th>Id</th>
            <th>Usuario</th>
            <th>Correo</th>
            <th>Nombre</th>
            <th>Roles</th>
            <th>Acciones</th>
          </tr>
        </thead>
        <tbody>
          {usuarios.map((u) => (
            <tr key={u.id}>
              <td>{u.id}</td>
              <td>{u.username}</td>
              <td>{u.email}</td>
              <td>{u.nombreCompleto}</td>
              <td>
                {u.roles.map((r) => (
                  <span key={r} className="etiqueta">
                    {r}{" "}
                    <button
                      type="button"
                      onClick={() => {
                        const rol = roles.find((x) => x.nombre === r);
                        if (rol) quitarRol(u, rol.id);
                      }}
                    >
                      ×
                    </button>
                  </span>
                ))}
                <select
                  onChange={(e) => {
                    const v = Number(e.target.value);
                    if (v) asignarRol(u, v);
                    e.target.value = "";
                  }}
                  defaultValue=""
                >
                  <option value="">+ rol</option>
                  {roles.map((r) => (
                    <option key={r.id} value={r.id}>
                      {r.nombre}
                    </option>
                  ))}
                </select>
              </td>
              <td>
                <button type="button" onClick={() => abrirEdicion(u)}>
                  Editar
                </button>{" "}
                <button type="button" onClick={() => cambiarClave(u)}>
                  Clave
                </button>{" "}
                <button type="button" onClick={() => retirar(u)}>
                  Retirar
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
