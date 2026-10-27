<<<<<<< HEAD
# 8_tasks.md — v1: Gestión Profesoral

Regla: no se avanza de fase con la anterior en rojo. Un commit por fase
como mínimo (0_METODOLOGIA §4.1).

## Fase 0 — Inicio (ya cerrada al escribir este documento)

- [x] Leer módulo, entrevista e historias.
- [x] Resolver la tensión del cliente y las preguntas abiertas → `2_spec.md`.

## Fase 1 — Elaboración (ya cerrada)

- [x] `1_constitution.md`, `0_mapa_versiones.md`.
- [x] `2_spec.md` con clarificaciones.
- [x] `3_plan.md` + chequeo de constitución (PASA).
- [x] `4_research.md`, `5_data_model.md`, `6_contracts.md`.
- [x] `7_quickstart.md`, `8_tasks.md` (este documento).
- [ ] `9_checklist.md` firmado → Compuerta 3, **antes de programar**.

## Fase 2 — Construcción

Verificar = correr la sección correspondiente de `7_quickstart.md` y ver
el código de estado esperado.

La construcción sigue el **paso 0 / paso 1** de `0_mapa_versiones.md`:
primero una tabla completa de punta a punta (API **y** front), se para, se
escribe la decisión de estructura, y después se repite en las otras cuatro.

1. **Infraestructura base**
   - `db/gestion_profesoral.sql` (las 5 tablas de la v1 + catálogos).
   - `docker-compose.yml`, `Dockerfile` de la API, `.env.example`.
   - Verificar: `docker compose up -d --build` levanta sin errores.

**Paso 0 — la rebanada: `programa`**

2. **Historias 1, 2, 3 — `programa` completo** (la rebanada):
   controlador, servicio, repositorio, peticiones, **y su vista del front**
   (listado + formulario + errores 422). Es la tabla con más campos, más
   tipos y las 3 historias que recorren el ciclo completo del CRUD (ver
   `0_mapa_versiones.md`).
   Verificar: bloques "Historia 1/2/3" del quickstart + bloque "Frontend"
   para `programa`.
3. **Compuerta: revisión de estructura (paso 0)** — revisión con UN recurso
   construido (back/front/contrato/las dos, ver `0_mapa_versiones.md`) y
   **decisión escrita** en `4_research.md`: «se revisó y se conserva» con la
   razón, o «se revisó y se cambia esto» — y si cambia, se actualiza la
   constitución y el `3_plan.md` **antes** de tocar la segunda tabla.
   Verificar: existe la entrada nueva en `4_research.md`.

**Paso 1 — la repetición: las otras cuatro, con el patrón aprobado**

4. **Historia 5 — áreas de conocimiento** (CRUD completo, `id` natural
   `VARCHAR(6)`, duplicados → 409).
   Verificar: bloque "Historia 5".
5. **Historia 6 — términos clave** (CRUD + duplicados y retirados → 409).
   Verificar: bloque "Historia 6".
6. **Historia 7 — líneas de investigación** (CRUD + PATCH parcial).
   Verificar: bloque "Historia 7".
7. **Historia 4 — redes** (CRUD + url opcional).
   Verificar: bloque "Historia 4".

**Transversales (aplican a los 5 recursos)**

8. **Historia 8 — paginación transversal** en los 5 controllers (`total`
   global, `limite` 1..100, default 20).
   Verificar: bloque "Historia 8".
9. **Historia 9 — endurecer validación y manejo de errores** (middleware,
   SQL parametrizado revisado en los 5 repositorios, mensajes sin exponer
   el motor).
   Verificar: forzar un error de SQL Server (por ejemplo, apagar la BD un
   instante) y confirmar que la API responde 500 genérico, no la excepción
   cruda.
10. **Historia 10 — frontend de las 5 vistas**: listados + formularios +
    manejo de errores 422 por campo + aviso cuando la API no responde.
    Verificar: bloque "Frontend" del quickstart.

### Historia 10 — estado al 2026-09-23 (rama-sofia)

**Hecho y commiteado** (`a34dd0c feat(frontend)`):

- `src/services/api.ts` + `src/services/recursos.ts`: cliente HTTP genérico
  (timeout 8s, 204 → `undefined`, 422 → `ErrorDetallado` por campo) y una
  operación por recurso (listar/crear/reemplazar/retirar).
- `src/components/`: `comun/` (`Aviso`, `TablaDatos`, `CampoFormulario`) y
  `recurso/` (`ListadoRecurso`, `FormularioRecurso`) — presentación pura,
  sin fetch.
- `src/pages/VistaRecurso.tsx` + `src/pages/useListado.ts`: contenedor por
  catálogo (decisión lista/formulario, retiro con confirmación) y carga
  vía `services/`.
- `src/config/recursos.ts`: definición de las 5 pestañas (áreas, términos,
  líneas, programas, redes) contra `6_contracts.md`; `src/modelos/recurso.ts`.
- `src/App.tsx`: pestañas; `src/main.tsx`; `src/estilos.css`.
- Verificado en Docker: build `tsc` 0 errores, 5 listados contra la API,
  errores 422 junto al campo, resiliencia (API apagada → aviso, no pantalla
  en blanco).

**Falta (pendiente de Sofía):**

- [ ] Migrar los estilos a **Tailwind CSS** según la constitución:
      hoy hay `src/estilos.css` plano y `className` propios en los
      componentes. Queda agregar Tailwind (config
      `tailwind.config.js` + PostCSS) y reemplazar las clases.
- [ ] Dos cargas de datos duplicadas (cada listado y el formulario montan
      su propio estado). Está previsto consolidar con un único servicio:
      `services/recursos.ts` expone `obtenerPorId` y la decisión
      lista/formulario queda solo en `pages/VistaRecurso.tsx`.

## Fase 3 — Transición

- [ ] `9_checklist.md` revisado y firmado (por una persona).
- [ ] Quickstart completo corrido desde cero en máquina limpia
      (`docker compose down -v` y repetir todo).
- [ ] Merge a `main` vía PR, tag `v1`, enlaces entregados.
=======
# Tareas v1
- [x] Spec kit y script SQL
- [ ] Desarrollo API y Frontend
>>>>>>> origin/rama-sofia
