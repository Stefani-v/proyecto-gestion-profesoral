<<<<<<< HEAD
# 2_spec.md — v1: Gestión Profesoral

## Propósito

Construir el CRUD (API REST + Frontend) de las 5 tablas del módulo que no tienen clave foránea: `area_conocimiento`, `termino_clave`,
`linea_investigacion`, `programa`, `red`. Estas son los catálogos base
sobre los que se apoyará todo lo demás (docentes, evaluaciones, becas) en
la v2.

## Alcance

**Incluye:** las 5 tablas de la tabla anterior, con sus 10 historias de
usuario (`historias_usuario_gestion_profesoral.md`), su API REST, su
frontend, y la carga de los datos de referencia disponibles
(`area_conocimiento`, 218 códigos del catálogo institucional que trae el
script de BD; `programa` arranca vacía — ver D7).

**NO incluye:** la tabla `docente` ni ninguna tabla con FK (eso es v2);
autenticación (v3); dashboards y consultas multitabla (v4).

## Historias de usuario de esta versión

Referencia completa en `historias_usuario_gestion_profesoral.md`. Resumen:

| #   | Historia                                      | Recurso                      |
| --- | --------------------------------------------- | ---------------------------- |
| 1   | Registrar los programas académicos            | `programa`                   |
| 2   | Corregir un programa (parcial)                | `programa`                   |
| 3   | Retirar un programa que se cerró              | `programa`                   |
| 4   | Registrar las redes académicas                | `red`                        |
| 5   | Mantener el catálogo de áreas de conocimiento | `area_conocimiento`          |
| 6   | Registrar términos clave con su traducción    | `termino_clave`              |
| 7   | Registrar y corregir líneas de investigación  | `linea_investigacion`        |
| 8   | Que un listado largo no tumbe la pantalla     | transversal (paginación)     |
| 9   | Que los datos no se corrompan                 | transversal (validación/SQL) |
| 10  | Ver y editar desde una pantalla               | frontend                     |

## Criterios de aceptación (consolidados, ver detalle por historia en 6_contracts.md)

Ver `6_contracts.md` para el detalle exacto de cada endpoint. A nivel de
versión, la v1 está TERMINADA cuando:

1. Los 5 recursos responden CRUD completo (crear, listar, consultar por
   id, reemplazo completo, corrección parcial, retirar) con JSON y los
   códigos de estado correctos.
2. El borrado es lógico en las 5 tablas; los listados solo devuelven activos.
3. El frontend permite ver y editar los 5 catálogos, consumiendo la API por
   HTTP (nunca la base de datos directamente).
4. Ninguna consulta SQL concatena datos del cliente.
5. `docker compose up -d --build` levanta la base de datos, la API y el
   frontend con un solo comando, y el `7_quickstart.md` pasa de punta a
   punta en una máquina limpia.

## Clarificaciones (Compuerta 1)

Esta sección resuelve toda ambigüedad encontrada en el material fuente.
Nada de lo siguiente se improvisa en el código sin que primero quede
escrito aquí.

### C1 — La tensión "retirar programa" vs. "conservar graduados/experiencia"

**La tensión (de la entrevista):** Mauricio quiere que un programa cerrado
desaparezca del listado para que nadie vincule docentes nuevos. Patricia
exige que los graduados de ese programa y la experiencia de quienes
dictaron ahí sigan apareciendo en los informes, porque la agencia
acreditadora los pide.

**Decisión:** "Retirar" un programa es un **borrado lógico**
(`activo = 0`), nunca un borrado físico. Un programa retirado:

- Deja de aparecer en `GET /api/programas` (el listado por defecto).
- Responde `404` si se consulta directamente por `GET /api/programas/{id}`.
- **Sigue existiendo en la base de datos**, para que futuras versiones
  puedan consultar esos registros mediante un filtro explícito de "incluir
  inactivos", pero la decisión de NO borrar físicamente es la que lo deja
  posible.
- Esto satisface a Mauricio (no aparece para vincular docentes nuevos) y a
  Patricia (el dato no se pierde) al mismo tiempo, porque "quitar del
  listado" y "borrar el dato" son cosas distintas — la entrevista los
  confundía bajo la misma palabra "eliminar".

Esta misma decisión aplica, por consistencia (Artículo 4 de la
constitución), a las otras 4 tablas de esta versión.

### C2 — ¿Quién asigna el identificador? (pregunta abierta #1 de la entrevista)

La entrevista deja explícitamente sin resolver: en `linea_investigacion`
es autoincremental, en `red` es `idr`, en `termino_clave` es el término
mismo. **Decisión, tabla por tabla:**

| Tabla                 | Identificador      | Quién lo asigna                                                                                                                                                    |
| --------------------- | ------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `area_conocimiento`   | `id` (`VARCHAR(6)`) | Quien registra — son los códigos del catálogo institucional (`'1A01'`, `'5C01'`, …), cuya forma (`VARCHAR(6)`) viene en el script de BD. Un `id` autogenerado INT no cabría con esos códigos; por eso el identificador es natural, como en `termino_clave` |
| `termino_clave`       | `termino` (string) | Quien registra — es un identificador natural, así lo dice la Historia 6 ("no puede haber dos términos iguales: el término es el identificador")                    |
| `linea_investigacion` | `id` (int)         | El sistema (IDENTITY)                                                                                                                                              |
| `programa`            | `id` (int)         | El sistema (IDENTITY)                                                                                                                                              |
| `red`                 | `idr` (int)        | El sistema (IDENTITY) — la entrevista no distingue `idr` de un id común; es el mismo patrón, solo con otro nombre de columna heredado del modelo de datos original |

### C3 — Duplicados: ¿qué código HTTP?

Ninguna historia especifica el código exacto para "no se puede duplicar
un identificador natural" (Historia 6 para `termino_clave`, Historia 9 en
general). **Decisión:** se usa `409 Conflict` con un cuerpo:

```json
{
  "error": "conflicto",
  "mensaje": "Ya existe un registro con ese identificador."
}
```

Se elige `409` (y no `422`) porque el problema no es la forma del dato
(que sí está bien formada) sino un conflicto de estado con lo que ya existe
en el servidor — es el uso estándar de HTTP para esta situación.

El `409` **también aplica si el identificador ya existió y fue retirado**
(`activo = 0`): el identificador natural sigue ocupado aunque el registro
esté inactivo, así que crear uno nuevo con la misma clave responde `409`,
y nunca un `422` de forma ni un `500` — es un conflicto de estado, no una
petición mal formada.

### C4 — Corrección parcial (`PATCH`) sobre un registro retirado

Ninguna historia lo dice explícitamente. **Decisión, por consistencia con
el criterio "consultar un retirado responde 404"**: `PATCH` y `PUT` sobre
un id que existe pero está `activo = 0` también responden `404` (no se
puede editar algo que, desde afuera, "no existe"). Si se necesita
reactivar un registro, eso es una historia nueva para una versión futura
— no se construye aquí porque nadie la pidió.
Un `DELETE` sobre un registro que ya está inactivo responde `404`.

### C5 — Formato de fechas y validación de `programa`

- `fecha_inicio`: obligatoria, formato `YYYY-MM-DD`. Si el valor no puede
  leerse como fecha en ese formato → `422` (no se "adivina" el formato).
- `fecha_cierre`: opcional (un programa activo no tiene fecha de cierre
  todavía). Si se manda, no puede ser anterior a `fecha_inicio` (422 si lo
  es). También en formato `YYYY-MM-DD`; si no → `422`.
- `cohortes` y `graduados`: enteros, `>= 0` (422 si son negativos o no
  enteros). En `POST`, si no se mandan, se asume `0` (no son parte de los
  campos "obligatorios" de la Historia 1, que solo exige
  nombre/tipo/nivel/fecha_inicio/ciudad/facultad).
- En `PUT` (reemplazo completo) `cohortes` y `graduados` **sí son
  obligatorios** (422 si faltan): el Artículo 8 define el contraste
  didáctico PUT completo vs PATCH parcial, así que un `PUT` que no declare
  todo el estado no es un reemplazo completo. `fecha_cierre` sigue siendo
  opcional también en `PUT` (enviar `null` es declararlo vacío, no
  omitirlo).

### C6 — Límite y semántica de `total` en la paginación

La Historia 8 exige que se informe cuál límite se aplicó, pero no dice el
número por defecto, ni qué significa `total`. **Decisión:**

- `?limite=N`: `N` entero entre `1` y `100` (inclusive). Fuera de ese
  rango, o si `N` no es un entero → `422`. Por defecto (sin parámetro):
  `20` (Artículo 9 de la constitución).
- `total` = cantidad **global** de filas activas que cumplen el filtro,
  sin aplicar `limite` (es decir, cuántas hay en toda la tabla ACTIVA).
  `datos` = solo la página pedida (hasta `limite`). Así el cliente sabe si
  hay más resultados.

## Fuera de alcance / [NECESITA ACLARACIÓN] que NO se resuelve aquí

- Pregunta abierta #2 de la entrevista ("¿se puede corregir el número de
  graduados hacia abajo?"): la Historia 2 SÍ permite corregir `graduados`
  por PATCH sin restricción de dirección (no hay historia que lo prohíba),
  así que se permite. Se anota en `4_research.md` como decisión, no como
  ambigüedad, porque la Historia 2 ya la resuelve implícitamente al no
  poner esa restricción.
- Pregunta abierta #3 ("dos programas iguales en dos ciudades"): no hay
  historia que pida unicidad de `nombre` en `programa` — no se implementa
  una restricción de unicidad que nadie pidió. Queda para que el cliente
  lo aclare en una versión futura si le importa.
=======
# Especificacion Funcional � v1

## 1. Proposito
CRUD de tablas sin FK del modulo Gestion Profesoral.

## 2. Requisitos Funcionales
- RF1: GET /api/{tabla}
- RF2: GET /api/{tabla}/{id}
- RF3: POST /api/{tabla}
- RF4: PUT /api/{tabla}/{id}
- RF5: DELETE /api/{tabla}/{id} (Borrado logico)
>>>>>>> origin/rama-sofia
