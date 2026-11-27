# 9_checklist.md — v2: Gestión Profesoral

Cada casilla la marca **una persona del equipo** (no una IA), revisando la
parte que escribió otro integrante. Regla: no se escribe código con esta
lista en rojo.

## Requisitos medibles, únicos y verificables

- [x ] Las **11 tablas de la v2** (`docente`, `estudios_realizados`,
  `docente_departamento`, `intereses_futuros`, `evaluacion_docente`,
  `reconocimiento`, `experiecia`, `red_docente`, `estudio_ac`,
  `apoyo_profesoral`, `beca`) tienen sus endpoints documentados en
  `6_contracts.md` con el código de estado exacto.
- [x ] Las **5 tablas de la v1** conservan sus endpoints y contratos,
  salvo el `409` nuevo de C5 cuando tienen asociaciones v2 activas.
- [ ] Existen **80 procedimientos** (`16 entidades con CRUD × 5 verbos`) en
      `db/sp_v1.sql`, `db/sp_santiago_v2.sql` y `db/sp_v2_restantes.sql`, y el
      conteo se comprueba con `sys.procedures`.
- [ ] **Ningún repositorio contiene SQL de negocio**: solo
      `CommandType.StoredProcedure` y parámetros `@`. Se revisó archivo por
      archivo.
- [ ] Los listados paginados devuelven `{total, limite, datos}`, aceptan
      `?limite=1..100` (default 20) y responden `204` si no hay activos.
      Las opciones no se paginan y devuelven `{datos}`.
- [ ] Todos los listados y consultas filtran `activo = 1`.
- [ ] El disparador `trg_estudios_realizados_total` existe y actualiza
      `docente.total_estudios` en INSERT, UPDATE y DELETE lógico.
- [ ] `docente.total_estudios` no aparece en ningún body de entrada ni se
      envía como parámetro desde la API; si llega, responde `422`.
- [ ] `activo` no aparece en ningún body de entrada; si llega, responde
      `422`.
- [ ] Los arreglos de esquema están aplicados: `estudios_realizados.id`
      `IDENTITY`, `red_docente.fecha_fin DATE`, `docente.nacionalidad`,
      `docente_departamento.programa`, `docente.total_estudios`.
- [ ] Cada FK se elige de un desplegable cargado desde
      `/api/opciones/{recurso}`; el desplegable muestra nombre y manda
      clave.
- [ ] La FK opcional (`lineaInvestigacionPrincipal`) permite «(ninguna)» y
      guarda `null`, nunca `0` ni cadena vacía.
- [ ] Las tablas puente repetidas responden `409`; las que no tienen
      atributos no exponen `PUT`/`PATCH` (responden `405`).
- [ ] Las relaciones uno a uno responden `409` con fila activa y reactivan
      la inactiva.
- [ ] Retirar un maestro con detalle activo responde `409`; sin detalle,
      `204`.
- [ ] Crear un hijo con padre inexistente responde `409` en castellano;
      un `500` es criterio fallado.
- [ ] Los mensajes de error no exponen nombres de tablas, columnas,
      `SqlException` ni códigos HTTP.
- [ ] La interfaz no muestra «PUT», «PATCH», «422», «FK» ni nombres de
      tablas.
- [ ] La interfaz abre y avisa si la API está apagada.

## Compuerta 1 — Clarificaciones

- [ ] La tensión "retirar maestro con detalle activo" está resuelta en
      `2_spec.md` C5 y coincide con el servicio.
- [ ] Los arreglos de esquema están en `2_spec.md` C3 y en
      `5_data_model.md`, con la razón en `4_research.md` D-v2-6.
- [ ] La diferencia de stack con `VERSION_2.md` está explicada en
      `2_spec.md` C1 y `4_research.md` D-v2-1.
- [ ] Las reglas de tablas puente (C7), uno a uno (C8), disparador (C10),
      errores (C11), validaciones (C12) y `PATCH` (C14) están escritas y no
      hay `[NECESITA ACLARACIÓN]` pendiente.
- [ ] Las decisiones que quedan fuera de alcance están en `2_spec.md`
      C20.

## Compuerta 2 — Constitución

- [ ] `3_plan.md` fue revisado artículo por artículo contra
      `1_constitution.md` (con la enmienda v2) y no hay ninguna fila en
      rojo.
- [ ] El SQL de negocio está en `db/gestion_profesoral.sql`, no en los
      repositorios.
- [ ] Las operaciones de varias filas usan una sola transacción.

## Antes de cerrar (Compuerta 3, esta misma)

- [ ] El quickstart (`7_quickstart.md`) se corrió de punta a punta en una
      máquina limpia (`docker compose down -v` incluido).
- [ ] La regresión de la v1 pasó completa, con los mismos códigos que
      antes salvo el `409` nuevo de C5 (maestro con asociaciones v2
      activas).
- [ ] La colección de pruebas incluye los casos felices y los que deben
      fallar (409, 422, 404, 405).
- [x ] El frontend muestra docentes con su detalle y permite agregar varios
  renglones en un solo envío.
- [ x] El frontend muestra apoyo y beca desde el estudio.
- [ x] Las tablas puente sin atributos no tienen botón de editar.
- [x ] No hay ningún secreto (cadena de conexión, contraseña) escrito en el
  código o en un archivo versionado; `.env` está en `.gitignore`;
  `.env.example` existe.
- [x ] `docker compose up -d --build` desde cero funciona con un solo
  comando.
- [X ] `PROMPTS.md` contiene los prompts reales y las correcciones que se le
  hicieron a la IA.

## Firma

| código y revisión | Santiago |12/11/2026 |
| --- | | sofia |
| Código y Revisión |Stefanía Valencia | 19/11/2026 |

**Mientras esta lista tenga casillas sin marcar, la Fase 2 (Construcción)
no debería empezar.**
