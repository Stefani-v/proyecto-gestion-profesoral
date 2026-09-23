# 4_research.md — v1: Gestión Profesoral

Decisiones numeradas, con su alternativa descartada y la razón. Nada de esto se re-discute sin volver a este documento primero.

La numeración de decisiones es **única por versión** y no se debe repetir entre versiones. Para esta versión se utiliza el formato `D-v1-N`. Las decisiones de versiones posteriores deberán utilizar `D-v2-N`, `D-v3-N`, etc.

## D-v1-1 — Dapper como ejecutor, con SQL a mano, en vez de ADO.NET puro o Entity Framework Core

**Alternativa descartada:** ADO.NET puro (`SqlCommand` escrito a mano) y Entity Framework Core.

**Razón:** el Artículo 2 de la constitución pide SQL parametrizado visible y controlado por el equipo, no generado. **Dapper** cumple: SIEMPRE parametriza (`@parametro`) y jamás genera SQL — solo mapea filas a objetos; cada consulta queda escrita en el repositorio. EF Core se descarta porque genera SQL que el equipo no ve línea por línea, lo cual dificulta sustentar en la revisión individual "qué consulta corre exactamente y por qué es segura". ADO.NET puro se descarta por verbosidad: duplicar a mano el mapeo `SqlDataReader → objeto` en los 5 repositorios no agrega control real, solo líneas, y el stack elegido por el equipo fija Dapper.

## D-v1-2 — Repositorio genérico interno, pero rutas específicas

**Alternativa descartada:** una interfaz `IRepository<T>` explotada por un único `GenericController` con `/api/{tabla}`.

**Razón:** eso es exactamente lo que `0_METODOLOGIA.md` §6.1 prohíbe (una API de dominio con un pedazo genérico adentro paga los costos de las dos formas). En cambio, SÍ se factoriza el código repetido de "abrir conexión, ejecutar la consulta con Dapper y mapear el resultado" en métodos protegidos reutilizables dentro de cada Repository — eso es reutilización de código, no una ruta genérica. Las rutas y los tipos de request/response siguen siendo específicos por recurso.

## D-v1-3 — Capa `Service` explícita desde la v1

**Alternativa descartada:** omitir `Service` en v1 y validar dentro del Repository.

**Razón:** el stack decidido por el equipo (Artículo 3 de la constitución) fija
`Controller → Service → Repository` desde el día 1. Las reglas de negocio de la
v1 (fechas de `programa`, límites enteros, duplicados → 409, `limite` de
paginación) viven en el `Service`; los repositorios quedan delgados (solo
persistencia con Dapper). La capa existe aunque sea pequeña, porque es el
andamiaje que la v2 necesita para reglas más complejas (docente-programa,
evaluaciones).

## D-v1-4 — `409 Conflict` para identificadores duplicados

Ver `2_spec.md` C3. Elegido sobre `422` porque el dato en sí está bien formado; el problema es un conflicto de estado con el servidor, que es exactamente para lo que existe `409` en el estándar HTTP.

## D-v1-5 — `termino_clave` usa el término como clave primaria (string)

**Alternativa descartada:** agregar un `id` autoincremental y dejar `termino` como columna única.

**Razón:** la Historia 6 dice explícitamente "el término es el identificador". Agregar un id sintético hubiera sido inventar un campo que nadie pidió, y hubiera complicado la ruta (`GET /api/terminos-clave/{id}` vs. `/{termino}`) sin ningún beneficio para esta versión.

## D-v1-6 — `PATCH` y `PUT` sobre un registro retirado responden 404

Ver `2_spec.md` C4. Se prefirió consistencia con el criterio de "consultar un retirado responde 404" (presente en las Historias 3, 4, 5, 6, 7) sobre inventar un comportamiento distinto para escritura.

## D-v1-7 — Semilla de datos de catálogo

El Excel institucional (`Mapa_conocimiento/`) con los 218 registros de `area_conocimiento` y los 191 de `programa` **no fue provisto** en este ejercicio. `db/gestion_profesoral.sql` carga la semilla de catálogos (solo `area_conocimiento`, 218 filas del script del curso; `programa` arranca vacía porque el Excel no trae las columnas obligatorias), y dentro del script se deja un comentario `-- TODO: reemplazar por la carga completa del Excel institucional` en el punto exacto donde debe pegarse el `INSERT` real.

Esto se documenta explícitamente en `7_quickstart.md`.

## D-v1-8 — `area_conocimiento.id` es VARCHAR(6) natural, no un autogenerado

**Alternativa descartada:** mantener `id INT IDENTITY` (el plan original).

**Razón:** el script de BD del curso trae los códigos reales del catálogo
institucional (`'1A01'`, `'5C01'`, …) en `VARCHAR(6)`, y la semilla carga
esos 218 códigos. Un `id` numérico autogenerado no convivía con esos
códigos: o se inventaba un `id` sintético aparte (un campo que nadie pidió)
o se descartaban los códigos (romper la fuente). Se conserva el código y lo
asigna quien registra, igual que `termino` en `termino_clave` (C2). Esto
además trae el `409 Conflict` al catálogo de áreas (C3), que antes solo
estaba en términos clave.

## D-v1-9 — `PUT` de `programa` exige `cohortes` y `graduados` (422 si faltan)

**Alternativa descartada:** que `PUT` los asuma `0` cuando no se mandan.

**Razón:** el Artículo 8 fija el contraste didáctico PUT (reemplazo
completo → 422 si falta un campo) vs PATCH (parcial → 200). En `POST` los
dos campos tienen default `0` porque son opcionales al crear; en `PUT`
declarar todo incluye decir sus valores. Si faltaran y se reasumieron `0`,
un `PUT` que olvidó mandarlos silenciosamente "borraría" los contadores con
los que sí contaban — exactamente el tipo de pérdida silenciosa que el
Artículo 8 quiere impedir. `fecha_cierre` sigue opcional: se envía `null`
explícito.

## D-v1-10 — `total` es global y `limite` acepta 1..100

**Alternativa descartada:** `total` = filas de la página (equivale a
"¿cuántas traje?", no "¿cuántas hay?") y `limite` sin tope.

**Razón:** la Historia 8 pide que la pantalla no se tumbe con listados
largos; para saber si hay más datos el cliente necesita el conteo global,
no el de la página. El tope `100` evita que un `limite=1000000` anule el
propósito de la paginación; `1..100` da margen de sobra para listados
completos por pantalla. Fuera del rango el request es mal formado → `422`.

## D-v1-11 — POST sobre un identificador retirado responde 409, no 500

**Alternativa descartada:** dejar que la `SqlException` de PK duplicado
salga como `500` genérico.

**Razón:** retirar un registro es borrado lógico (Artículo 4), así que su
identificador sigue existiendo en la tabla aunque esté `activo = 0`. Crear
uno nuevo con ese identificador es un conflicto de estado (el dato ya
está), no un error del servidor: `409 Conflict`, con el mensaje amigable ya
definido en C3. Aplicar esto en `termino_clave` y en `area_conocimiento`,
los dos recursos con identificador natural.
