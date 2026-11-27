import { useEffect, useState } from "react";
import { pedirJson } from "../services/api";
import { ErrorApi } from "../services/api";

interface Ruta { clave: string; descripcion: string; }
interface Rol {
  id: number;
  nombre: string;
  descripcion: string | null;
  fechaCreacion: string;
  usuariosActivos: number;
  permisos: Ruta[];
}

export function VistaRoles() {
  const [roles, setRoles] = useState<Rol[]>([]);
  const [rutas, setRutas] = useState<Ruta[]>([]);
  const [cargando, setCargando] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [modo, setModo] = useState<"lista" | "crear" | "editar">("lista");
  const [editando, setEditando] = useState<Rol | null>(null);
  const [form, setForm] = useState({ nombre: "", descripcion: "" });
  const [permisosEdit, setPermisosEdit] = useState<Set<string>>(new Set());
  const [guardando, setGuardando] = useState(false);

  async function cargar() {
    setCargando(true);
    setError(null);
    try {
      const r = await pedirJson<{ datos: Rol[] }>("/api/roles?limite=100");
      setRoles(r.datos ?? []);
      const rr = await pedirJson<{ datos: Ruta[] }>("/api/rutas");
      setRutas(rr.datos ?? []);
    } catch (e) {
      setError(e instanceof ErrorApi ? e.message : "Error al cargar.");
    } finally {
      setCargando(false);
    }
  }

  useEffect(() => { void cargar(); }, []);

  function abrirNuevo() {
    setForm({ nombre: "", descripcion: "" });
    setPermisosEdit(new Set());
    setEditando(null);
    setModo("crear");
  }

  function abrirEdicion(r: Rol) {
    setForm({ nombre: r.nombre, descripcion: r.descripcion ?? "" });
    setPermisosEdit(new Set(r.permisos.map((p) => p.clave)));
    setEditando(r);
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
        const creado = await pedirJson<Rol>("/api/roles", {
          method: "POST",
          body: JSON.stringify({ nombre: form.nombre, descripcion: form.descripcion || null }),
        });
        // asignar permisos si se marcaron
        if (permisosEdit.size > 0) {
          await pedirJson(`/api/roles/${creado.id}/permisos`, {
            method: "PUT",
            body: JSON.stringify({ rutas: Array.from(permisosEdit) }),
          });
        }
      } else if (editando) {
        await pedirJson(`/api/roles/${editando.id}`, {
          method: "PUT",
          body: JSON.stringify({ nombre: form.nombre, descripcion: form.descripcion || null }),
        });
        await pedirJson(`/api/roles/${editando.id}/permisos`, {
          method: "PUT",
          body: JSON.stringify({ rutas: Array.from(permisosEdit) }),
        });
      }
      volver();
    } catch (e) {
      setError(e instanceof ErrorApi ? e.message : "Error al guardar.");
    } finally {
      setGuardando(false);
    }
  }

  async function retirar(r: Rol) {
    if (!window.confirm(`¿Retirar el rol ${r.nombre}?`)) return;
    try {
      await pedirJson(`/api/roles/${r.id}`, { method: "DELETE" });
      void cargar();
    } catch (e) {
      alert(e instanceof ErrorApi ? e.message : "Error al retirar.");
    }
  }

  function togglePermiso(clave: string) {
    const s = new Set(permisosEdit);
    if (s.has(clave)) s.delete(clave); else s.add(clave);
    setPermisosEdit(s);
  }

  if (cargando) return <p>Cargando…</p>;

  if (modo === "crear" || modo === "editar") {
    return (
      <div>
        <h2>{modo === "crear" ? "Nuevo rol" : "Editar rol"}</h2>
        {error && <p className="aviso error">{error}</p>}
        <form onSubmit={guardar}>
          <label>
            Nombre
            <input value={form.nombre} onChange={(e) => setForm({ ...form, nombre: e.target.value })} />
          </label>
          <label>
            Descripción
            <input value={form.descripcion} onChange={(e) => setForm({ ...form, descripcion: e.target.value })} />
          </label>
          <fieldset>
            <legend>Permisos</legend>
            {rutas.map((r) => (
              <label key={r.clave} style={{ display: "block" }}>
                <input
                  type="checkbox"
                  checked={permisosEdit.has(r.clave)}
                  onChange={() => togglePermiso(r.clave)}
                />
                {r.clave} — {r.descripcion}
              </label>
            ))}
          </fieldset>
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
      <h2>Roles</h2>
      {error && <p className="aviso error">{error}</p>}
      <button type="button" onClick={abrirNuevo}>
        + Nuevo rol
      </button>
      <table>
        <thead>
          <tr>
            <th>Id</th>
            <th>Nombre</th>
            <th>Descripción</th>
            <th>Usuarios activos</th>
            <th>Permisos</th>
            <th>Acciones</th>
          </tr>
        </thead>
        <tbody>
          {roles.map((r) => (
            <tr key={r.id}>
              <td>{r.id}</td>
              <td>{r.nombre}</td>
              <td>{r.descripcion}</td>
              <td>{r.usuariosActivos}</td>
              <td>{r.permisos.map((p) => p.clave).join(", ")}</td>
              <td>
                <button type="button" onClick={() => abrirEdicion(r)}>
                  Editar
                </button>{" "}
                <button type="button" onClick={() => retirar(r)}>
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
