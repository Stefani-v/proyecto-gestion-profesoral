# Reparto de trabajo — v2: Gestión Profesoral

Documento operativo del equipo. No reemplaza a `8_tasks.md` (la fuente del
qué). Este reparto es **por tabla y full-stack**: cada persona es dueña del
esquema, los 5 procedimientos, la API, la vista y las pruebas de sus tablas.
Las piezas compartidas tienen un solo dueño para evitar conflictos.

## 1. Dueños por tabla

| Persona | Tablas v2 | SPs v2 | Rutas | Rol extra |
| ------- | --------- | ------: | ----- | --------- |
| **Sofía** | `docente`, `intereses_futuros`, `docente_departamento` | 15 | `/api/docentes`, `/api/intereses-futuros`, `/api/vinculaciones-docente` | 409 en castellano y colección de pruebas con las peticiones que deben fallar |
| **Santiago** | `estudios_realizados`, `apoyo_profesoral`, `beca`, `estudio_ac` | 20 | `/api/estudios-realizados`, `/api/apoyos-profesorales`, `/api/becas`, `/api/estudios-area` | Disparador `trg_estudios_realizados_total` y script SQL consolidado |
| **Stefania** | `evaluacion_docente`, `reconocimiento`, `experiencia`, `red_docente` | 20 | `/api/evaluaciones-docente`, `/api/reconocimientos`, `/api/experiencias`, `/api/redes-docente` | Middleware/helper de errores, `db/init.sh`, regresión de la v1 y transición |

Total: **55 procedimientos de la v2** (15 + 20 + 20). Con los **25 de la v1**
se llega a los **80**.

### 1.1 Qué incluye “full-stack” por tabla

Por cada tabla, su dueño entrega:

- los 5 procedimientos (`sp_listar_*`, `sp_consultar_*`, `sp_crear_*`,
  `sp_actualizar_*`, `sp_eliminar_*`);
- repositorio, servicio, controlador, peticiones y modelo;
- la vista o configuración de la vista;
- las pruebas felices de su tabla y los casos de fallo que le correspondan.

Los casos de fallo transversales (409, 422, 404, 405) se centralizan en la
colección de Sofía.

## 2. Reglas de trabajo

- **Un solo dueño por archivo compartido**:
  - `db/gestion_profesoral.sql`: **Santiago**. Cada dueño entrega su bloque
    de DDL/SP; Santiago lo consolida. Nadie más edita el archivo final.
  - `db/init.sh`: **Stefania**.
  - `Excepciones/ErrorSqlHelper.cs` y `Middleware/ManejadorErroresMiddleware.cs`:
    **Stefania**.
  - `Excepciones/MensajesConflicto.cs` y la colección de pruebas:
    **Sofía**.
  - `Program.cs` e inyección de dependencias: **Santiago** integra; cada
    dueño puede aportar un método de extensión para su módulo.
  - `frontend/src/config/recursos.ts`: **Sofía** integra; cada dueño tiene su
    archivo `recursos-<persona>.ts` para no chocar.
  - `VistaRecursoV2`, `SelectorRelacion`, `DetalleDocente`,
    `FormularioDocente`, `services/opciones.ts`, `services/detalle.ts` y la
    configuración de Tailwind: **Sofía**.
  - `DetalleEstudio.tsx`: **Santiago**.
- Todo por rama y PR. Los prompts reales se anotan en `PROMPTS.md`.
- No hay SQL de negocio en C#: solo `CommandType.StoredProcedure`.
- Tailwind se usa en las vistas nuevas de la v2; no se reescribe la v1.

## 3. Fase A — el motor

| # | Tarea | Responsable | Verificación |
| - | ----- | ----------- | ------------ |
| 1 | Los 5 cambios de esquema en el script consolidado | **Santiago**, con el DDL de cada dueño; revisa **Stefania** | `docker compose down -v` y `db-init` en verde |
| 2 | `db/init.sh` v2: 19 tablas, 218 áreas y 25 SPs de la v1; al cerrar la fase se amplía a 80 SPs y el disparador | **Stefania** | conteos exactos en cada corte |
| 3 | 25 procedimientos de las 5 tablas de la v1 | **Santiago** | patrón revisado |
| 4 | Refactor de los 5 repositorios de la v1 a procedimientos | **Santiago** | regresión v1 |
| 5 | Regresión de la v1 existente (sin asociaciones v2) | **Stefania** | bloque del quickstart |
| 6 | 55 procedimientos de las 11 tablas de la v2 | **Sofía / Santiago / Stefania** | `sys.procedures` = 80 |
| 7 | Disparador `trg_estudios_realizados_total` | **Santiago** | crear, editar y retirar estudios |
| 8 | Middleware/helper `547/2627/2601/50000 → 409` | **Stefania** | hijo huérfano → 409 |
| 9 | Catálogo de mensajes 409 en castellano | **Sofía** | revisión de textos |
| 10 | Base de Tailwind | **Sofía** | `npm run build` |
| 11 | Esqueleto de la colección de pruebas | **Sofía** | corre contra la API |

**Orden obligatorio:** 3, 4 y 5 antes de 6. La v1 es el banco de pruebas
del patrón; no se multiplica en las 11 tablas hasta que pase. La condición
de “ya cargado” de `init.sh` se amplía por cortes: tablas y áreas al
empezar, 25 SPs con la v1, 80 SPs y disparador al cerrar la fase. Los
**409 nuevos de la v1** se implementan y prueban en Fase B, cuando existan
los repositorios hijos. 9, 10 y 11 pueden avanzar en paralelo.

## 4. Fase B — los recursos

| # | Tarea | Responsable(s) |
| - | ----- | -------------- |
| 12 | Endpoint `/api/opciones/{recurso}` | **Santiago** (API) + **Sofía** (consumo) |
| 13 | `docente` (CRUD y agregado `GET /api/docentes/{cedula}`) | **Sofía** |
| 14 | Estudios en lote del docente | **Santiago** |
| 15 | Evaluaciones, experiencias y reconocimientos en lote | **Stefania** |
| 16 | `estudios_realizados`, `apoyo_profesoral`, `beca` y `estudio_ac` | **Santiago** |
| 17 | `evaluacion_docente`, `reconocimiento`, `experiencia` y `red_docente` | **Stefania** |
| 18 | `intereses_futuros` y `docente_departamento` | **Sofía** |
| 19 | Frontend compartido y vistas de Sofía | **Sofía** |
| 20 | `DetalleEstudio` y vistas de estudios | **Santiago** |
| 21 | Vistas de evaluaciones, reconocimientos, experiencias y red | **Stefania** |
| 22 | Pruebas felices de cada tabla | cada dueño |
| 23 | 409 nuevos de la v1: `programa`, `red`, `termino_clave`, `area_conocimiento` y `linea_investigacion` | **Santiago**, con los repositorios hijos de **Sofía** y **Stefania** |
| 24 | Colección de fallos (409, 422, 404, 405) | **Sofía** |
| 25 | Regresión final de la v1, ya con los 409 nuevos | **Stefania** |

## 5. Interfaces y puntos de integración

- **`docente` es el hub.** `GET /api/docentes/{cedula}` se compone en el
  servicio de Sofía con 5 consultas: docente + estudios + evaluaciones +
  experiencias + reconocimientos. No hay un `sp_detalle_docente`.
- Cada repositorio hijo expone:
  - `ListarPorDocenteAsync(cedula, limite)` para el detalle y los endpoints
    anidados;
  - `TieneActivosPorDocenteAsync(cedula)` para el 409 de retirar docente.
- Los servicios de Santiago y Stefania validan el docente activo con
  `IDocenteRepositorio.ExisteActivoAsync`.
- Los 409 de la v1 usan:
  - `IDocenteDepartamentoRepositorio.TieneActivosPorProgramaAsync`;
  - `IRedDocenteRepositorio.TieneActivosPorRedAsync`;
  - `IInteresesFuturosRepositorio.TieneActivosPorTerminoAsync`;
  - `IEstudioAcRepositorio.TieneActivosPorAreaAsync`;
  - `IDocenteRepositorio.TieneActivosPorLineaAsync`.
- **Opciones y 80 SPs:** cada `sp_listar_*` acepta `@limite INT = 20` y
  `NULL` significa “todos los activos”. Las opciones llaman con `NULL`; los
  listados normales siguen validando 1..100. Los listados anidados usan
  filtros opcionales (`@docente`, `@estudio`, etc.) y el `total` cuenta solo
  el conjunto filtrado. Así no se agrega un SP 81 ni SQL en C#.
- **Mensajes 409:** `MensajesConflicto` de Sofía es la única fuente de los
  textos; los servicios y el middleware lo usan.

## 6. Fase 3 — Transición

| Tarea | Responsable |
| ----- | ----------- |
| `9_checklist.md` revisado y firmado; cada dueño revisa lo ajeno | **Stefania** coordina |
| Quickstart completo desde cero (`docker compose down -v`) | **Stefania** |
| Colección de pruebas completa en verde | **Sofía** + todos |
| Revisión de `PROMPTS.md` | **Stefania** |
| Merge a `main` vía PR y tag `v2` | **Stefania** |

## 7. Dónde verificar

- Motor: “Verificación del motor” y “Regresión de la v1” de `7_quickstart.md`.
- Opciones: bloque “Opciones para desplegables”.
- Docente: bloque “Docente”.
- Detalle: bloque “Detalle en lote”.
- Estudios: bloque “Estudios realizados”.
- Puentes: “Tabla puente con atributos” y “Tabla puente sin atributos”.
- Uno a uno: “Uno a uno: apoyo y beca”.
- Línea de investigación: bloque nuevo de 409 con docente activo.
- Frontend: bloque “Frontend”.
