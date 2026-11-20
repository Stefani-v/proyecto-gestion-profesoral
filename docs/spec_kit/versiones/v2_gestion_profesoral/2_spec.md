# 2_spec.md — v2: Gestión Profesoral

## Propósito

Completar el módulo Gestión Profesoral con las **11 tablas que tienen clave
foránea**, operables desde la interfaz, y llevar **todo el CRUD de las 16
tablas del módulo** (las 5 de la v1 incluidas) a **procedimientos
almacenados**. La versión incluye, además, un **disparador** que mantiene
solo el contador `docente.total_estudios`, desplegables para cada clave
foránea y pantallas de maestro-detalle. La v1 debe seguir funcionando
completa.

## Alcance

**Incluye:**

- Las 11 tablas de la v2: `docente`, `estudios_realizados`,
  `docente_departamento`, `intereses_futuros`, `evaluacion_docente`,
  `reconocimiento`, `experiecia`, `red_docente`, `estudio_ac`,
  `apoyo_profesoral`, `beca`.
- Los arreglos de esquema aprobados (ver C3).
- Los procedimientos `sp_listar_*`, `sp_consultar_*`, `sp_crear_*`,
  `sp_actualizar_*` y `sp_eliminar_*` de las **16 tablas**.
- El disparador de `docente.total_estudios` (ver C10).
- La refactorización de los 5 repositorios de la v1 para que solo invoquen
  procedimientos.
- El mapeo de errores de integridad de SQL Server a **409** (ver C11).
- Los endpoints de opciones para desplegables.
- Las pantallas de la v2: docentes con su detalle, tablas puente y
  formularios con desplegables.
- La colección de pruebas con los casos felices y los que deben fallar.
- La regresión completa de la v1.

**NO incluye:**

- Login, contraseñas, tokens, sesiones ni permisos por rol (v3).
- CRUD de `usuario`, `rol` ni `rol_usuario` (v3).
- Consultas multitabla de reportes, dashboard con gráficos, páginas
  corporativas, PWA ni publicación (v4).
- Borrado físico de registros: todo sigue siendo lógico.
- Reactivar maestros retirados desde la interfaz (no se pidió).
- Reglas de negocio no documentadas en esta spec, como un tope superior
  para `evaluacion_docente.calificacion` o la unicidad de nombres de
  programas (ver C20).

## Historias de usuario de esta versión

| # | Historia | Recurso(s) |
| - | -------- | ---------- |
| 11 | Registrar docentes con todos sus datos y su línea de investigación | `docente` |
| 12 | Ver y mantener el detalle de un docente sin salir de su pantalla | `docente` + detalle |
| 13 | Registrar estudios realizados y su apoyo profesional o beca | `estudios_realizados`, `apoyo_profesoral`, `beca` |
| 14 | Asignar programas, dedicación y modalidad a un docente | `docente_departamento` |
| 15 | Asociar intereses futuros (términos clave) a un docente | `intereses_futuros` |
| 16 | Asociar redes y áreas de conocimiento a docentes y estudios | `red_docente`, `estudio_ac` |
| 17 | Elegir toda clave foránea desde un desplegable con nombres, no con códigos | transversal |
| 18 | Recibir un conflicto claro (409) cuando una relación no es válida | transversal |
| 19 | Que el total de estudios del docente se mantenga solo | `docente.total_estudios` |
| 20 | Seguir usando la v1 completa, ahora por procedimientos almacenados | v1 |
| 21 | Operar la v2 desde la interfaz, sin jerga técnica | frontend |

## Criterios de aceptación (consolidados)

Ver `6_contracts.md` para el detalle exacto de cada endpoint. La v2 está
TERMINADA cuando:

1. Las 5 tablas de la v1 conservan su CRUD completo y su interfaz
   (regresión).
2. Las 11 tablas de la v2 tienen CRUD completo (listar, consultar, crear,
   reemplazar, corregir parcial, retirar) y su interfaz. Excepciones
   deliberadas: las tablas puente sin atributos solo asignan y retiran
   (C7), y los uno a uno reactivan una fila inactiva por `POST` (C8).
3. **Los cinco verbos de las 16 tablas pasan por procedimientos
   almacenados**: en los repositorios no queda SQL de negocio escrito a
   mano, solo la invocación del procedimiento.
4. **Al menos un disparador funciona**: al insertar, actualizar o retirar un
   `estudios_realizados`, `docente.total_estudios` cambia sin que la API lo
   envíe.
5. Cada clave foránea se elige de un **desplegable cargado desde la API**,
   que muestra un nombre legible y manda la clave.
6. La clave foránea opcional acepta **«(ninguna)»** y guarda `null`.
7. Crear o modificar un hijo con un padre inexistente **o retirado**
   responde **409** en castellano; un **500** es criterio fallado.
8. Las tablas puente se asignan y se retiran **con sus dos claves**, y
   repetir la pareja responde **409**.
9. El detalle se ve y se agrega **desde el maestro**, en la misma pantalla,
   y varios renglones viajan en **un solo envío transaccional**.
10. El borrado es lógico y **todos los listados filtran `activo = 1`**.
11. La interfaz **no habla en jerga**: no muestra «PUT», «PATCH», «422»,
    «FK» ni nombres de tablas.
12. **La regresión de la v1 pasa completa** (`7_quickstart.md` §Regresión).

## Clarificaciones (Compuerta 1)

Esta sección resuelve toda ambigüedad encontrada en el material fuente.
Nada de lo siguiente se improvisa en el código sin que primero quede
escrito aquí.

### C1 — El stack de la v2 es el del repositorio, no el del ejemplo PHP

`VERSION_2.md` describe el ejemplo del curso en **PHP 8.3 + PDO +
MariaDB**, con front en PHP. Este repositorio tiene decidido otro stack
desde la v1 (Artículo 2 de la constitución): **C# / .NET 10 / ASP.NET
Core + Dapper + SQL Server 2022**, front **React + TypeScript + Vite +
Tailwind**. La v2 **conserva ese stack**.

Las ideas pedagógicas de `VERSION_2.md` se adaptan, no se copian:

| En el ejemplo PHP/MariaDB | En este proyecto |
| ------------------------- | ---------------- |
| `CALL sp_...(?)` con PDO | `CommandType.StoredProcedure` con Dapper y parámetros `@` |
| `CREATE OR REPLACE PROCEDURE` | `CREATE OR ALTER PROCEDURE` |
| `DELIMITER $$` | No existe en SQL Server; el cuerpo va entre `BEGIN` y `END` |
| Tres disparadores (uno por evento) | Un solo disparador `AFTER INSERT, UPDATE, DELETE` por conjunto |
| `SIGNAL SQLSTATE '45000'` | `THROW 50000, 'mensaje', 1` |
| Errores 1452 / 1062 / 1451 | Errores 547 / 2627 / 2601 |
| `LAST_INSERT_ID()` | `SCOPE_IDENTITY()` o `OUTPUT INSERTED.*` |
| `closeCursor()` | No aplica en ADO.NET |

> `VERSION_2.md` remite a secciones de `0_METODOLOGIA.md` que no existen en
> este repositorio. Es una discrepancia del material, no un bloqueo: las
> reglas que sí aplican están recogidas aquí y en la constitución.

### C2 — La v1 se refactoriza a procedimientos (no hay dos estilos)

Toda la v1 (las 5 tablas sin FK) pasa por los mismos procedimientos que la
v2. No se deja un repositorio con SQL a mano "porque ya funcionaba": el
criterio 3 es sobre las **16 tablas**. La regresión de la v1 se corre
después del cambio y debe seguir dando los mismos códigos y cuerpos.

Los procedimientos de la v1 se escriben con el mismo molde que los de la
v2: listar devuelve dos result sets (total y página), consultar/crear/
actualizar devuelven la fila, eliminar devuelve `{filas}`.

### C3 — Arreglos de esquema aprobados

| Tabla | Antes | Después | Razón |
| ----- | ----- | ------- | ----- |
| `estudios_realizados` | `id INT NOT NULL` (sin `IDENTITY`) | `id INT IDENTITY(1,1) NOT NULL` | El id lo debe asignar la base; hoy el cliente tendría que inventarlo. |
| `red_docente` | `fecha_fin VARCHAR(45)` | `fecha_fin DATE NULL` | Es una fecha; como texto no se puede validar ni comparar. |
| `docente` | `nacionalidaad` | `nacionalidad` | Corrige el error de digitación. |
| `docente_departamento` | `departamento` | `programa` | La columna referencia `programa(id)`; el nombre anterior confundía. La **tabla** conserva su nombre. |
| `docente` | (no existe) | `total_estudios INT NOT NULL DEFAULT 0` | Campo derivado que mantiene el disparador (C10). |

`activo` ya existe en las 19 tablas desde la v1: no se agrega de nuevo.

El cambio de `estudios_realizados.id` a `IDENTITY` **no se puede aplicar
sobre una tabla con datos** de forma sencilla. Por eso la v2 exige recrear
el volumen de SQL Server (`docker compose down -v`) una vez, antes de
correr el script nuevo. La base de la v2 se carga desde cero.

### C4 — Convención de los procedimientos y forma de devolver datos

- Nombre: `sp_<verbo>_<tabla>` con los verbos `listar`, `consultar`,
  `crear`, `actualizar`, `eliminar`.
- Definición: `CREATE OR ALTER PROCEDURE`, `SET NOCOUNT ON`, parámetros
  `@nombre`.
- **Listar** devuelve **dos result sets**: el primero con una fila y una
  columna `total` (conteo global de activos); el segundo con la página
  pedida (hasta `@limite`). El repositorio lee ambos con
  `QueryMultipleAsync`.
- **Consultar**, **crear** y **actualizar** devuelven **la fila como quedó
  guardada** (incluye defaults y lo calculado por el disparador).
- **Eliminar** hace `UPDATE ... SET activo = 0` y devuelve una fila con
  `filas` (cantidad afectada). Si no había fila activa, `filas = 0` y el
  servicio responde 404.
- Los procedimientos de listar y consultar **siempre filtran
  `activo = 1`**.
- El repositorio **no arma SQL**: solo `CommandType.StoredProcedure` y
  parámetros. Nada de `SELECT`, `INSERT`, `UPDATE` ni `DELETE` en C#.
- `PATCH` no tiene procedimiento propio: el servicio lee la fila actual,
  mezcla los campos enviados y llama al `sp_actualizar_*` completo. Así el
  SQL de actualización existe una sola vez.

### C5 — Retirar un maestro con detalle activo responde 409

Con borrado lógico, la base no impide retirar un padre que todavía tiene
hijos activos. Es una regla de negocio y se decide aquí:

- `sp_eliminar_docente` comprueba si hay filas activas en
  `estudios_realizados`, `evaluacion_docente`, `experiecia`,
  `reconocimiento` o en las tablas puente que lo referencian
  (`docente_departamento`, `intereses_futuros`, `red_docente`). Si hay al
  menos una, lanza `THROW 50000` con un mensaje en castellano; el middleware
  lo traduce a **409**. El servicio delega en el procedimiento, sin borrado
  en cascada.
- `sp_eliminar_estudios_realizados` comprueba `apoyo_profesoral`, `beca` y
  `estudio_ac` con la misma regla.
- La misma regla aplica a los maestros de la v1 cuando tienen asociaciones
  activas de la v2: `programa` con `docente_departamento`, `red` con
  `red_docente`, `termino_clave` con `intereses_futuros` y
  `area_conocimiento` con `estudio_ac`.

No hay borrado en cascada. El usuario debe retirar primero el detalle.

### C6 — Maestro-detalle: una pantalla y un solo envío

- En la interfaz, al abrir un `docente` se ven sus `estudios_realizados`,
  `evaluacion_docente`, `experiecia` y `reconocimiento` en la misma
  pantalla.
- Al abrir un `estudios_realizados` se ven su `apoyo_profesoral` y su
  `beca` (relaciones uno a uno), también en la misma pantalla.
- Para agregar varios renglones de detalle, el cliente envía **un arreglo
  de filas en una sola petición** al endpoint de la colección anidada
  (`POST /api/docentes/{cedula}/estudios-realizados`, etc.).
- El repositorio abre **una transacción**, ejecuta un `sp_crear_*` por
  fila y hace `COMMIT` solo si todas salieron bien. Si una falla, hace
  `ROLLBACK`: no queda medio registro.
- El detalle también tiene sus rutas propias (`/api/estudios-realizados`,
  etc.) para consultarlo, corregirlo o retirarlo individualmente. Las
  rutas anidadas son la comodidad de la pantalla del maestro, no un
  contrato distinto.

### C7 — Tablas puente: pareja repetida siempre es 409

- La clave de una tabla puente es la pareja completa.
- `POST` con una pareja que ya existe, **activa o retirada**, responde
  **409**. No se reactiva automáticamente una pareja retirada: si se
  quiere volver a asignar, se decide en una versión futura; en la v2 el
  identificador compuesto sigue ocupado.
- `DELETE` se hace con las **dos claves** en la URL, en el orden que fije
  el contrato (por ejemplo,
  `/api/intereses-futuros/{docente}/{terminoClave}`).
- Las tablas puente sin atributos (`intereses_futuros`, `estudio_ac`) no
  tienen `PUT` ni `PATCH`.
- Las tablas puente con atributos (`docente_departamento`, `red_docente`)
  sí tienen `PUT` y `PATCH`, identificadas por la pareja.
- Retirar una pareja es borrado lógico (`activo = 0`).

### C8 — Relaciones uno a uno: `apoyo_profesoral` y `beca`

- La PK es `estudios`, que es a la vez FK a `estudios_realizados(id)`.
- Solo puede haber **una fila activa** por estudio. Crear otra con la misma
  clave responde **409**.
- Si existe una fila **inactiva** para ese estudio, un `POST` la
  **reactiva** (`activo = 1`) y actualiza sus campos, en vez de fallar con
  409. Es una excepción deliberada a la regla de las tablas puente (C7):
  aquí la clave no es una pareja que se asigna, sino un detalle único que
  puede volver a habilitarse. Queda escrito en `4_research.md`.
- `DELETE` retira lógicamente (`activo = 0`); una segunda vez responde
  404.
- No se puede crear un `apoyo_profesoral` ni una `beca` para un
  `estudios_realizados` inexistente o retirado: **409**.

### C9 — Las claves foráneas no se digitan

- Toda FK se elige de un desplegable cargado desde la API.
- El desplegable muestra una etiqueta legible y manda la clave:
  - `docente`: `nombres + apellidos`, manda `cedula`.
  - `programa`: `nombre`, manda `id`.
  - `area_conocimiento`: `gran_area · area · disciplina`, manda `id`.
  - `termino_clave`: `termino`, manda `termino`.
  - `red`: `nombre`, manda `idr`.
  - `linea_investigacion`: `nombre`, manda `id`.
  - `estudios_realizados`: `titulo + universidad`, manda `id`.
- Las opciones se cargan solo de registros **activos**.
- Si la FK es opcional, el desplegable incluye «(ninguna)» y manda
  `null`. En la v2 la única FK opcional es
  `docente.linea_investigacion_principal`; las demás son obligatorias.
- El endpoint de opciones es `GET /api/opciones/{recurso}` y devuelve
  `{datos: [{clave, etiqueta}]}` (204 si no hay opciones activas).

### C10 — Disparador A: `docente.total_estudios`

Se elige la propuesta A de `VERSION_2.md`, adaptada a SQL Server:

- Un **solo** disparador `trg_estudios_realizados_total` sobre
  `estudios_realizados`, `AFTER INSERT, UPDATE, DELETE`.
- Trabaja **por conjuntos** con `inserted` y `deleted`, nunca con cursores
  fila a fila.
- Recalcula `docente.total_estudios` contando
  `estudios_realizados` con `activo = 1` para cada docente afectado.
- Cubre INSERT, UPDATE y DELETE. Como el borrado es lógico, **retirar un
  estudio es un UPDATE** y también dispara el recálculo; el caso DELETE
  queda cubierto por completitud.
- Si un estudio cambia de docente, se recalculan **los dos** docentes
  (el viejo y el nuevo).
- `total_estudios` es de **solo lectura** para el cliente: no aparece en
  los bodies de `POST`/`PUT`/`PATCH` y la API nunca lo envía como
  parámetro. Se comprueba haciendo la operación por la interfaz y viendo
  que el valor cambia solo.

### C11 — Errores de integridad: 409, nunca 500

El middleware de errores se amplía para mirar el número de la
`SqlException`:

| Número | Qué significa | Respuesta |
| ------ | ------------- | --------- |
| `547` | Violación de FK (hijo con padre inexistente, o padre con hijos si hubiera borrado físico) | **409** con mensaje en castellano |
| `2627` | Violación de clave única o primaria | **409** |
| `2601` | Violación de índice único | **409** |
| `50000` | `THROW` de negocio lanzado por un procedimiento | **409** con el mensaje del `THROW` |
| otro | Error real del motor o del servidor | **500** genérico, sin exponer detalles |

El `409` usa el sobre `{error: "conflicto", mensaje: "..."}` del Artículo
9. Los mensajes son en castellano y no mencionan nombres de tablas,
columnas ni errores del motor.

Cuando la regla depende de los datos que la base ya tiene (retirar un
maestro con detalle activo, FK inexistente, pareja duplicada), el
procedimiento lanza `THROW 50000` y el middleware traduce el número a 409.
Cuando depende del contenido de la petición (fechas, campos obligatorios,
`limite`), el servicio lanza `ValidacionExcepcion` o `ConflictoExcepcion`.
Las dos vías producen el mismo sobre `{error, mensaje}`.

### C12 — Validaciones de campos y fechas

- Fechas en formato `YYYY-MM-DD`; un valor ilegible → 422.
- `docente.fecha_nacimiento <= hoy`; si es futura → 422.
- `docente.fecha_actualizacion`: si no se envía en `POST`, se usa la fecha
  del día; en `PUT` es obligatoria (reemplazo completo); en `PATCH` se
  conserva si no se envía.
- `experiecia.fecha_fin >= fecha_inicio` cuando `fecha_fin` no es null.
- `docente_departamento.fecha_salida >= fecha_ingreso` cuando no es null.
- `beca.fecha_fin >= fecha_inicio` cuando no es null.
- `red_docente.fecha_fin >= fecha_inicio` cuando no es null.
- `evaluacion_docente.calificacion >= 0`. No se fija tope superior porque
  el material fuente no lo define (C20).
- `estudios_realizados.tipo` acepta `pregrado`, `especializacion`,
  `maestria` o `doctorado` (mismos valores que `programa.tipo`). Otro
  valor → 422.
- `ins_acreditada` y `con_apoyo` son `TINYINT` y se exponen como booleanos
  (`true`/`false`), no como 0/1.
- Los campos de texto obligatorios no pueden venir vacíos ni solo con
  espacios → 422.
- `total_estudios` y `activo` nunca se aceptan en el body; si llegan,
  → 422.

### C13 — Identificadores

| Tabla | Identificador | Quién lo asigna |
| ----- | ------------- | --------------- |
| `docente` | `cedula` (INT) | Quien registra (documento real). Duplicado → 409. |
| `estudios_realizados` | `id` (INT IDENTITY) | La base. |
| `evaluacion_docente` | `id` (INT IDENTITY) | La base. |
| `reconocimiento` | `id` (INT IDENTITY) | La base. |
| `experiecia` | `id` (INT IDENTITY) | La base. |
| `docente_departamento` | (`docente`, `programa`) | Quien registra la pareja. |
| `intereses_futuros` | (`docente`, `termino_clave`) | Quien registra la pareja. |
| `red_docente` | (`red`, `docente`) | Quien registra la pareja. |
| `estudio_ac` | (`estudio`, `area_conocimiento`) | Quien registra la pareja. |
| `apoyo_profesoral` | `estudios` | El estudio al que pertenece. |
| `beca` | `estudios` | El estudio al que pertenece. |

### C14 — `PATCH` siempre es parcial y no cambia claves

- `PUT` es reemplazo completo: si falta un campo obligatorio → 422.
- `PATCH` acepta cualquier subconjunto de campos editables y conserva el
  resto; si el body queda vacío → 422.
- Las claves (`cedula`, `id`, parejas de las tablas puente, `estudios` de
  los uno a uno) **no se cambian** por `PATCH` ni por `PUT`; van en la URL.
- Si el body de `PUT` incluye una clave distinta a la de la URL → 422.
- `PATCH` y `PUT` sobre un registro retirado → 404.
- `PATCH` no escribe SQL propio: carga la fila, mezcla y llama al
  procedimiento de actualización completo (C4).

### C15 — `activo` no se edita desde el cliente

`activo` se maneja solo con `DELETE` (retirar) y con la reactivación
interna de `apoyo_profesoral`/`beca` (C8). No aparece en los bodies de
creación, reemplazo ni corrección, y no se devuelve como campo editable.
Los listados siempre filtran `activo = 1`.

### C16 — Rutas y nombres de recursos

| Tabla | Ruta |
| ----- | ---- |
| `docente` | `/api/docentes` |
| `estudios_realizados` | `/api/estudios-realizados` |
| `evaluacion_docente` | `/api/evaluaciones-docente` |
| `reconocimiento` | `/api/reconocimientos` |
| `experiecia` | `/api/experiencias` |
| `docente_departamento` | `/api/vinculaciones-docente` |
| `intereses_futuros` | `/api/intereses-futuros` |
| `red_docente` | `/api/redes-docente` |
| `estudio_ac` | `/api/estudios-area` |
| `apoyo_profesoral` | `/api/apoyos-profesorales` |
| `beca` | `/api/becas` |
| opciones de desplegable | `/api/opciones/{recurso}` |

La tabla `docente_departamento` conserva su nombre en la base; la ruta usa
`vinculaciones-docente` porque es el término que entiende la interfaz. La
columna `departamento` se llama `programa` después del arreglo C3.

### C17 — `docente.total_estudios` es derivado

- No se acepta en `POST`, `PUT` ni `PATCH`.
- No lo calcula la API: lo mantiene el disparador (C10).
- Se devuelve en las respuestas de `docente` para que la pantalla lo
  muestre.
- Si la API lo enviara, el disparador no estaría demostrando nada y el
  criterio 4 quedaría fallado.

### C18 — El nombre `experiecia` se conserva

La tabla se llama `experiecia` (sin la segunda `i`) en el esquema provisto.
**No se renombra** para no romper el script ni las referencias del curso.
La ruta pública sí se escribe bien: `/api/experiencias`. El modelo de C#
puede llamarse `Experiencia`; el nombre físico de la tabla queda como está.

### C19 — Convenciones de la v1 que se conservan

- JSON en camelCase.
- Listados paginados con `?limite=N`, default 20, entre 1 y 100; fuera de
  rango → 422. El endpoint de opciones devuelve todos los activos.
- Sobre de listado `{total, limite, datos}`; listado vacío → 204.
- Errores `{error, mensaje}` y 422 `{error, detalles}`.
- `activo` nunca editable.
- Fechas `YYYY-MM-DD`.
- Los códigos de estado de la v1 no cambian, salvo el `409` nuevo de C5
  cuando el maestro tiene asociaciones activas de la v2: la regresión debe
  dar los mismos resultados en todo lo demás.

La única diferencia visible en la v1 es el `409` al retirar un maestro
que ya tiene asociaciones activas de la v2 (C5); el resto de los códigos
se conserva. Por dentro, el SQL ahora está en procedimientos, no en los
repositorios.

### C20 — Fuera de alcance / decisiones que NO se resuelven aquí

- **Tope superior de `evaluacion_docente.calificacion`:** no hay regla en
  el material fuente. Se valida `>= 0` y se deja el máximo abierto; si el
  cliente lo pide, se agrega en otra versión.
- **Unicidad de `programa.nombre`:** no se implementa; la v1 ya lo había
  dejado fuera.
- **Reactividad de parejas retiradas en tablas puente:** no se reactivan
  automáticamente; repetir la pareja da 409 (C7).
- **Reactivar un maestro retirado:** no se construye en la v2.
- **Borrado físico:** no se usa en ninguna tabla.
- **Login, roles, dashboard y reportes:** son de v3 y v4.
