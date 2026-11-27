# PROMPTS.md — v2: Gestión Profesoral

Bitácora de los prompts que **de verdad** se usaron para generar el código
de la v2, por chat y con IDE agéntico, y de **lo que hubo que corregirle a
la IA**.

> Los prompts de arranque de abajo fueron el punto de partida. La
> **Bitácora real** está al final: cada entrada se apoya en un commit
> concreto y registra resultado, fallo y corrección. No se entregan solo
> los prompts que funcionaron: las correcciones son la parte más valiosa.

## Formato de cada entrada

```text
### [fecha] — [tarea de 8_tasks.md]

Modalidad: chat | IDE agéntico
Documentos leídos: ...
Prompt:
  ...
Resultado: ...
Qué salió mal: ...
Corrección (prompt): ...
Verificación: comando / código de estado / captura
```

---

## Prompts de arranque

### 1. Refactor de la v1 a procedimientos (chat)

```text
Contexto: proyecto Gestión Profesoral, v2. Lee
docs/spec_kit/versiones/v2_gestion_profesoral/2_spec.md (C2, C4, C19),
6_contracts.md (convenciones y §1 a §5) y
backend/GestionProfesoral.Api/Repositorios/ProgramaRepositorio.cs.
Tarea: escribe los procedimientos sp_listar_programa, sp_consultar_programa,
sp_crear_programa, sp_actualizar_programa y sp_eliminar_programa en
db/gestion_profesoral.sql, y refactoriza ProgramaRepositorio para que solo
los invoque con CommandType.StoredProcedure.
Restricciones:
- Listar devuelve dos result sets: total y página.
- Consultar/crear/actualizar devuelven la fila.
- Eliminar hace UPDATE activo = 0 y devuelve filas.
- Nada de SQL en C#.
Verificación: corre el bloque "Regresión de la v1" de 7_quickstart.md.
```

### 2. Procedimientos de una tabla de la v2 (chat)

```text
Contexto: v2, tabla docente. Lee 5_data_model.md (docente),
6_contracts.md §2 y 2_spec.md C4, C10, C11, C12, C17.
Tarea: escribe los cinco procedimientos de docente en
db/gestion_profesoral.sql.
Restricciones:
- Nombres sp_listar_docente, etc.; CREATE OR ALTER; SET NOCOUNT ON.
- Listar filtra activo = 1 y devuelve total + página.
- No incluyas total_estudios en INSERT/UPDATE: lo calcula el disparador.
- Devuelve la fila como quedó guardada.
Verificación: SELECT COUNT(*) FROM sys.procedures ... y el bloque "Docente"
del quickstart.
```

### 3. Disparador de total_estudios (IDE agéntico)

```text
Lee 2_spec.md C10 y 3_plan.md §1. Implementa en
db/gestion_profesoral.sql el disparador trg_estudios_realizados_total
sobre estudios_realizados, AFTER INSERT, UPDATE, DELETE, por conjuntos con
inserted y deleted. Debe recalcular docente.total_estudios contando solo
estudios activos y cubrir el cambio de docente (recalcular el viejo y el
nuevo). No uses cursores. Muéstrame el SQL y explícame por qué el caso
UPDATE es el que cubre el borrado lógico.
```

### 4. Middleware de errores de integridad (IDE agéntico)

```text
Lee 2_spec.md C11 y 3_plan.md §5. Amplía
ManejadorErroresMiddleware/crea ErrorSqlHelper para que SqlException con
Number 547, 2627 o 2601 responda 409, y Number 50000 responda 409 con el
mensaje del THROW. Cualquier otro número debe seguir siendo 500 sin
exponer el mensaje del motor. No cambies los catch existentes de la v1.
Verificación: POST de un estudio con docente inexistente debe dar 409.
```

### 5. Recurso docente completo (chat)

```text
Contexto: v2. Lee 6_contracts.md §2, 5_data_model.md (docente) y
2_spec.md C12, C13, C14, C17.
Tarea: implementa DocenteController, DocenteServicio, DocenteRepositorio,
las peticiones de crear/reemplazar/parcial y el modelo, siguiendo el patrón
de la v1.
Restricciones:
- El repositorio solo invoca los sp_* con CommandType.StoredProcedure.
- Valida fechaNacimiento <= hoy; fechaActualizacion default hoy en POST y
  obligatoria en PUT.
- No aceptes totalEstudios ni activo.
- 409 para cédula duplicada y para línea de investigación inexistente.
- PUT y PATCH sobre retirado dan 404.
Verificación: bloque "Docente" del quickstart.
```

### 6. Detalle en lote (chat)

```text
Contexto: v2. Lee 2_spec.md C4, C6 y 6_contracts.md §3.
Tarea: implementa POST /api/docentes/{cedula}/estudios-realizados (y los
otros tres endpoints anidados) recibiendo {filas:[...]}.
Restricciones:
- Una sola transacción; si una fila falla, ROLLBACK y no se guarda nada.
- El docente sale de la URL, no del body.
- Devuelve 201 con {datos:[...]}.
- 422 si el lote está vacío o una fila es inválida; 409 si el docente no
  existe/está retirado.
Verificación: dos estudios en una petición y luego GET del docente con
totalEstudios = 2.
```

### 7. Frontend de docente (chat)

```text
Contexto: v2. Lee 6_contracts.md §2 y §3, 2_spec.md C9 y C19.
Tarea: crea VistaDocentes, FormularioDocente y DetalleDocente.
Restricciones:
- La línea de investigación se elige de un desplegable cargado desde
  /api/opciones/lineas-investigacion; muestra nombre y manda id; incluye
  «(ninguna)» que manda null.
- Al abrir un docente se ve su detalle y se pueden agregar varios estudios
  en un solo envío.
- No muestres PUT, PATCH, 422, FK ni nombres de tablas.
- Si la API no responde, la pantalla abre y avisa.
Verificación: bloque "Frontend" del quickstart.
```

### 8. Tablas puente (IDE agéntico)

```text
Contexto: v2. Lee 2_spec.md C7 y 6_contracts.md §8 a §11.
Tarea: implementa docente_departamento, intereses_futuros, red_docente y
estudio_ac.
Restricciones:
- Las tablas puente con atributos tienen PUT/PATCH; las que no tienen
  atributos no los exponen (405).
- Repetir una pareja da 409, esté activa o retirada.
- El DELETE usa las dos claves en la URL.
- No reactives parejas retiradas.
Verificación: asignar, repetir (409), retirar y PUT en una tabla sin
atributos (405).
```

---

## Bitácora real

### 2026-10-26 — Fase A.2/A.3: v1 a procedimientos y 80 SP (`aada26d`, `86abf99`)

Modalidad: chat
Documentos leídos: `2_spec.md` C2/C4/C10, `5_data_model.md`, `6_contracts.md` convenciones, `ProgramaRepositorio.cs`.

Prompt:

```text
Refactoriza los cinco repositorios de la v1 para que NO contengan SQL de
negocio: cada método debe invocar sp_listar/consultar/crear/actualizar/
eliminar_<tabla> con CommandType.StoredProcedure y parámetros @. Después
completa los procedimientos que faltan hasta 80 (16 entidades × 5 verbos):
listar devuelve total + página, consultar/crear/actualizar devuelven la fila,
eliminar hace UPDATE activo = 0 y devuelve {filas}. init.sh debe ejecutar
todos los sp_*.sql y verificar tablas, semilla y procedimientos. No escribas
SQL en C#.
```

Resultado: 25 SP de la v1 + 55 de la v2 = 80; repositorios limpios; regresión de la v1 corrida.

Qué salió mal: la primera pasada dejó firmas de SP que no coincidían con los parámetros que enviaban los repositorios, `init.sh` no ejecutaba todos los `sp_*.sql` y el disparador referenciaba `total_estudios` antes de que la columna estuviera consolidada.

Corrección (prompt):

```text
Ajusta cada CREATE OR ALTER PROCEDURE a los parámetros reales del repositorio
(usa sp_help o la firma del .cs como fuente). En init.sh, ejecuta todos los
archivos sp_*.sql con sqlcmd -b y falla si faltan tablas, áreas o SP. El
disparador debe compilar aunque total_estudios no exista todavía: guarda la
columna con IF COL_LENGTH antes de recalcular. Muéstrame el diff y el conteo
de sys.procedures.
```

Verificación: `SELECT COUNT(*) FROM sys.procedures WHERE name LIKE 'sp[_]%'` → 80; bloque «Regresión de la v1» del quickstart en verde.

---

### 2026-11-04 / 2026-11-11 — Fase B.7/B.8: docente, lote y campos de solo lectura (`ff4f515`, `a86534f`, `4ca801f`)

Modalidad: IDE agéntico
Documentos leídos: `6_contracts.md` §2/§3, `2_spec.md` C12/C13/C14, `CamposSoloLecturaMiddleware.cs`, `DocenteServicio.cs`.

Prompt:

```text
Implementa el recurso docente y las cuatro colecciones anidadas. Reglas:
- POST /api/docentes valida cédula duplicada (409) y fechaNacimiento futura (422).
- GET /api/docentes/{cedula} devuelve estudios, evaluaciones, experiencias y
  reconocimientos en la misma respuesta, sin tope de estudios.
- POST /api/docentes/{cedula}/<coleccion> recibe {filas:[...]} y guarda todo en
  UNA transacción: una fila inválida no deja nada guardado (422).
- Rechaza con 422 cualquier `activo` o `totalEstudios` que llegue en el body,
  incluso dentro de cada elemento de `filas`.
- La cédula sale de la URL, nunca del body.
```

Resultado: CRUD de docente y alta en lote de las cuatro colecciones, con el total calculado por el disparador.

Qué salió mal: el middleware de campos de solo lectura solo revisaba la raíz del JSON, así que `filas[].activo` se colaba; además el detalle de estudios tenía un tope que rompía la prueba de «varios renglones en un solo envío».

Corrección (prompt):

```text
Haz que CamposSoloLecturaMiddleware recorra recursivamente objetos y arreglos,
no solo las propiedades de primer nivel. Quita el Take/límite del detalle del
docente. Añade una prueba con dos estudios en una petición y otra con
`activo` dentro de `filas[0]`; esperados 201 y 422 respectivamente.
```

Verificación: `POST /docentes/.../estudios-realizados` con 2 filas → 201; `GET /docentes/{cedula}` → `totalEstudios` 2 y 2 estudios; body con `totalEstudios` → 422.

---

### 2026-11-04 — Fase B.6 + transversal 18: opciones y errores de integridad (`1b49cf1`, `4ed86e8`)

Modalidad: chat
Documentos leídos: `6_contracts.md` §1, `2_spec.md` C11, `ManejadorErroresMiddleware.cs`, `OpcionesServicio.cs`.

Prompt:

```text
Implementa GET /api/opciones/{recurso} para los siete recursos. Devuelve
{datos:[{clave,etiqueta}]}, solo activos, 204 si no hay filas y 404 si el
recurso no existe. Las áreas de conocimiento se llaman `areas-conocimiento`
y su clave viaja como número. Además mapea SqlException 547, 2627, 2601 y
50000 a 409 con mensaje en castellano; cualquier otro error debe ser 500
genérico, sin nombres de tabla, columna ni SQLSTATE.
```

Resultado: desplegables alimentados desde la API y creación de hijo huérfano respondiendo 409 en vez de 500.

Qué salió mal: el recurso de áreas se resolvía con otro nombre y las claves numéricas llegaban como texto, así que el desplegable mandaba `"1A01"`/`"3"` en vez del tipo que esperaba el SP; el mensaje de error del 500 filtraba detalle del motor.

Corrección (prompt):

```text
Registra `areas-conocimiento` como recurso válido y convierte la clave al tipo
del parámetro del SP antes de llamarlo. En el middleware, recorta el mensaje
del SqlException y devuelve siempre un texto controlado; conserva el mensaje
del THROW solo para Number 50000. Verifica con /opciones/no-existe (404) y
con un POST de estudio con docente 999999 (409).
```

Verificación: `GET /api/opciones/areas-conocimiento` → 200 con 218 opciones; `/opciones/no-existe` → 404; estudio huérfano → 409.

---

### 2026-11-04 — Fase B.14/B.15: frontend de v1 y v2 (`b4abf65`, `d389a0e`, `77a0655`, `5d40c25`, `cf6da7f`)

Modalidad: chat
Documentos leídos: `6_contracts.md` §2/§3/§8-§11, `2_spec.md` C9/C19, `App.tsx`, `pages/VistaRecurso.tsx`, `components/estudios/DetalleDocente.tsx`.

Prompt:

```text
Construye el frontend: cinco pestañas de la v1 más las pantallas de la v2.
- Todo FK se elige en un desplegable cargado desde /api/opciones/{recurso};
  muestra la etiqueta y manda la clave. La FK opcional incluye «(ninguna)»
  que envía null, nunca 0 ni cadena vacía.
- Los listados pueden responder 204: la pantalla debe quedar vacía sin error.
- En tablas con clave compuesta, DELETE/PUT usan las dos claves de la URL.
- Las tablas puente sin atributos solo muestran «asignar» y «retirar».
- No muestra PUT, PATCH, 422, FK ni nombres de tablas; si la API está apagada,
  la interfaz abre y avisa.
```

Resultado: pantallas operables con desplegables reales y alta en lote desde el detalle del docente.

Qué salió mal: las relaciones de los desplegables del formulario de estudio quedaron invertidas (el padre mostraba la clave del hijo), faltaban las cinco pestañas de la v1 y quedaron componentes/hooks duplicados muertos tras la integración de ramas.

Corrección (prompt):

```text
Corrige el mapeo clave→etiqueta de los desplegables de estudio: etiqueta =
nombre del padre, value = su clave, y «(ninguna)» = null. Restaura las cinco
pestañas de la v1. Elimina los componentes y hooks duplicados que ya no se
importan y vuelve a correr el typecheck. Verifica también el caso 204 y el
aviso de API caída con `docker compose stop api`.
```

Verificación: `npm run build` y `tsc --noEmit` en verde; frontend en `:8034` → 200; CRUD desde la interfaz sin jerga.

---

### 2026-11-11 — Fase A.1 + colección: arranque limpio, quickstart y pruebas (`00be20c`, `82885eb`, `1e0b6ab`, `553c42b`, `8406e2a`)

Modalidad: IDE agéntico
Documentos leídos: `7_quickstart.md`, `8_tasks.md`, `db/init.sh`, `docker-compose.yml`, `docs/pruebas_v2.ps1`.

Prompt:

```text
Deja el arranque en un solo comando y falla en vez de mentir:
- db-init espera a que SQL Server ACEPTE CONSULTAS y a que la base admita
  conexiones; luego carga gestion_profesoral.sql y todos los sp_*.sql con -b.
- La API debe arrancar solo cuando db-init termine con éxito.
- El quickstart verifica los SP dentro del contenedor sqlserver, no en el host.
- Escribe docs/pruebas_v2.ps1 con casos felices y de fallo (409, 422, 404,
  405) de la v2 y de la regresión de la v1, con PASS/FAIL y exit 1 si falla.
- Quita el SQL huérfano y la caché de Vite del control de versiones.
```

Resultado: `docker compose down -v && docker compose up -d --build` carga 19 tablas, 218 áreas, 80 SP y el trigger; colección de 622 líneas con casos de fallo.

Qué salió mal: `db-init` podía terminar en verde antes de que la base aceptara conexiones, el quickstart consultaba `127.0.0.1` desde dentro del contenedor (donde no está el puerto publicado) y había un `.sql` huérfano y `dist/` de Vite versionados.

Corrección (prompt):

```text
Añade en init.sh un bucle de espera con sqlcmd -Q 'SELECT 1' antes de CREATE
DATABASE y otro con -d gestion_profesoral antes de cargar el esquema; usa -b
en cada carga. En el quickstart, ejecuta sqlcmd dentro del servicio sqlserver
con -P "$MSSQL_SA_PASSWORD". Añade dist/ y el SQL huérfano a .gitignore y
elimínalos del índice. Verifica que db-init quede Exited (0).
```

Verificación: `docker compose ps` → db-init `Exited (0)`; consulta de `sys.procedures` → 80; `trg_estudios_realizados_total` presente.

---

### 2026-11-19 — Cierre: compuerta de 80 SP, errores sin jerga y docs (`df2e66d` + correcciones de cierre)

Modalidad: IDE agéntico
Documentos leídos: `9_checklist.md`, `7_quickstart.md`, `VERSION_2.md`, `db/init.sh`, `db/sp_v1.sql`, `frontend/src/services/api.ts`.

Prompt:

```text
Audita el estado real contra la checklist y arregla lo verificable:
- init.sh debe FALLAR si no hay exactamente 80 procedimientos y el trigger;
  un aviso no es una compuerta.
- El disparador de total_estudios ya tiene la columna en el DDL: quita el SQL
  dinámico y los comentarios que decían que todavía no existía.
- El fallback de errores del frontend no debe mostrar códigos HTTP al usuario.
- Corrige la documentación que sigue diciendo PHP/MariaDB, «16 tablas»,
  que los SP están en gestion_profesoral.sql, o que apunta a enlaces rotos.
No marques casillas que requieran firma humana y no inventes datos reales.
```

Resultado: compuerta estricta, trigger directo, mensaje genérico sin `status`, docs coherentes con el stack .NET/SQL Server y rutas reales de los SP.

Qué salió mal: `init.sh` solo imprimía un aviso si faltaban SP (la API podía arrancar con 25), el trigger arrastraba `sp_executesql` y comentarios obsoletos, `api.ts` caía a `La API respondió con el estado ${status}` y la documentación contradictoria seguía vigente.

Corrección (prompt):

```text
Sustituye SP_V1_ESPERADOS/SP_TOTAL_ESPERADOS por SP_ESPERADOS=80 y usa -ne en
la verificación final junto a tablas, áreas y trigger. Reemplaza el bloque
dinámico del trigger por un UPDATE directo sobre #afectados. Cambia el
fallback de api.ts por un mensaje en castellano sin el código. Ajusta
VERSION_2.md, 7_quickstart.md, 9_checklist.md y 0_mapa_versiones.md a los
hechos comprobados.
```

Verificación: con `SP_ESPERADOS=81` el init termina `exit=1` con
`SPs=80/81`; arranque limpio real → db-init `Exited (0)`, 80 SP, trigger,
`dotnet build` y `npm run build` sin errores, y 37/37 casos del smoke de
cierre (201, 204, 200, 404, 405, 409, 422), además de la colección
`docs/pruebas_v2.ps1`.
