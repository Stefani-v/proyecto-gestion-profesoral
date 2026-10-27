<<<<<<< HEAD
# 6_contracts.md — v1: Gestión Profesoral

Convenciones globales:

- Todas las respuestas son JSON.
- Todo listado acepta `?limite=N` (default `20`); `N` es un entero entre
  `1` y `100` inclusive (ver `2_spec.md` C6). Si no es numérico, es `0`, es
  negativo o supera `100` → `422`.
- `total` en un listado es la cantidad **global** de filas activas (sin
  aplicar `limite`); `datos` es solo la página pedida.
- Todo error de validación tiene el formato del Artículo 9 de
  `1_constitution.md`.
- `activo` nunca se expone como campo editable desde el cliente: se
  maneja solo con el endpoint de retirar.

---

## 1. `/api/areas-conocimiento`

### `GET /api/areas-conocimiento?limite=20`

`200 OK`

```json
{
  "total": 218,
  "limite": 20,
  "datos": [
    {
      "id": "1A01",
      "granArea": "Ciencias Naturales",
      "area": "Matemáticas",
      "disciplina": "Matemáticas puras",
      "activo": true
    }
  ]
}
```

Si no hay ninguna activa: `204 No Content` (sin cuerpo).

### `GET /api/areas-conocimiento/{id}`

`200 OK` con el objeto, o `404` si no existe o está inactiva:

```json
{
  "error": "no_encontrado",
  "mensaje": "No existe un área de conocimiento con ese id."
}
```

### `POST /api/areas-conocimiento`

El `id` lo asigna **quien registra** (ver `2_spec.md` C2): es el código del
catálogo institucional (`VARCHAR(6)`), igual que `termino` en términos
clave.

Body:

```json
{
  "id": "7A01",
  "granArea": "Ciencias Sociales",
  "area": "Educación",
  "disciplina": "Pedagogía"
}
```

`201 Created` con el objeto creado (incluye `id` y `activo: true`).
`422` si falta `id`, `granArea`, `area` o `disciplina`, o si `id` no tiene
exactamente 6 caracteres:

```json
{
  "error": "validacion",
  "detalles": [{ "campo": "area", "mensaje": "El campo area es obligatorio." }]
}
```

`409 Conflict` si el `id` ya existe, esté activo o retirado (el código del
catálogo sigue ocupado):

```json
{
  "error": "conflicto",
  "mensaje": "Ya existe un registro con ese identificador."
}
```

### `PUT /api/areas-conocimiento/{id}` (reemplazo completo)

Igual body que `POST` (con `id`, que debe coincidir con el de la URL; si
difiere → `422`). `200 OK` con el objeto actualizado. `422` si falta
algún campo obligatorio. `404` si el id no existe o está inactivo.

### `PATCH /api/areas-conocimiento/{id}` (corrección parcial)

Body con cualquier subconjunto de `granArea`/`area`/`disciplina` (el `id`
**no** se puede cambiar por PATCH: es la clave).
`200 OK`. `404` si no existe/inactivo.

### `DELETE /api/areas-conocimiento/{id}` (retirar — borrado lógico)

`204 No Content`. Segunda vez: `404`.

---

## 2. `/api/terminos-clave`

Identificador: el propio `termino` (string), va en la URL codificado.

### `GET /api/terminos-clave?limite=20`

`200 OK`:

```json
{
  "total": 1,
  "limite": 20,
  "datos": [
    {
      "termino": "machine learning",
      "terminoIngles": "machine learning",
      "activo": true
    }
  ]
}
```

Sin activos: `204`.

### `GET /api/terminos-clave/{termino}`

`200 OK` o `404`.

### `POST /api/terminos-clave`

```json
{ "termino": "aprendizaje de máquina", "terminoIngles": "machine learning" }
```

`201 Created`. `422` si falta `termino` o `terminoIngles`.
`409 Conflict` si el término ya existe — esté activo o retirado (el
identificador natural sigue ocupado, ver `2_spec.md` C3):

```json
{
  "error": "conflicto",
  "mensaje": "Ya existe un registro con ese identificador."
}
```

### `PUT /api/terminos-clave/{termino}`

Reemplazo completo. Body: `{ "termino": "...", "terminoIngles": "..." }` con
`termino` igual al de la URL (si difieren → `422`). Solo se puede corregir
`terminoIngles`; el término no se puede renombrar por PUT, porque es la
clave — para eso se retira y se crea uno nuevo. `200 OK` / `422` / `404`.

### `PATCH /api/terminos-clave/{termino}`

Corrige `terminoIngles`. `200 OK` / `404`.

### `DELETE /api/terminos-clave/{termino}`

`204`. Segunda vez: `404`.

---

## 3. `/api/lineas-investigacion`

### `GET /api/lineas-investigacion?limite=20`

`200 OK`:

```json
{
  "total": 1,
  "limite": 20,
  "datos": [
    {
      "id": 1,
      "nombre": "Inteligencia Artificial Aplicada",
      "descripcion": "...",
      "activo": true
    }
  ]
}
```

### `GET /api/lineas-investigacion/{id}` → `200` / `404`

### `POST /api/lineas-investigacion`

```json
{
  "nombre": "Sistemas Distribuidos",
  "descripcion": "Estudio de arquitecturas distribuidas y tolerancia a fallos."
}
```

`201`. `422` si falta `nombre` o `descripcion`.

### `PUT /api/lineas-investigacion/{id}` → reemplazo completo, `200`/`422`/`404`

### `PATCH /api/lineas-investigacion/{id}`

Permite cambiar solo `descripcion` (Historia 7, criterio 3). `200`/`404`.

### `DELETE /api/lineas-investigacion/{id}` → `204`, segunda vez `404`

---

## 4. `/api/programas`

### `GET /api/programas?limite=20`

`200 OK`:

```json
{
  "total": 1,
  "limite": 20,
  "datos": [
    {
      "id": 1,
      "nombre": "Ingeniería de Sistemas",
      "tipo": "pregrado",
      "nivel": "profesional",
      "fechaInicio": "1998-01-15",
      "fechaCierre": null,
      "cohortes": 45,
      "graduados": 1230,
      "ciudad": "Medellín",
      "facultad": "Facultad de Ingenierías",
      "activo": true
    }
  ]
}
```

### `GET /api/programas/{id}` → `200` / `404`

### `POST /api/programas`

```json
{
  "nombre": "Ingeniería de Sistemas",
  "tipo": "pregrado",
  "nivel": "profesional",
  "fechaInicio": "1998-01-15",
  "fechaCierre": null,
  "cohortes": 45,
  "graduados": 1230,
  "ciudad": "Medellín",
  "facultad": "Facultad de Ingenierías"
}
```

`201 Created`.
`422` si falta `nombre`, `tipo`, `nivel`, `fechaInicio`, `ciudad` o
`facultad` (ver `2_spec.md` C5):

```json
{
  "error": "validacion",
  "detalles": [
    { "campo": "facultad", "mensaje": "El campo facultad es obligatorio." }
  ]
}
```

`422` si `fechaInicio` no es una fecha válida en formato `YYYY-MM-DD` (p.
ej. `"2020-13-99"`, `"15/01/1998"` o un texto ilegible):

```json
{
  "error": "validacion",
  "detalles": [
    {
      "campo": "fechaInicio",
      "mensaje": "La fecha de inicio debe ser una fecha válida en formato YYYY-MM-DD."
    }
  ]
}
```

`422` si `tipo` no es uno de `pregrado|especializacion|maestria|doctorado`:

```json
{
  "error": "validacion",
  "detalles": [
    {
      "campo": "tipo",
      "mensaje": "El tipo debe ser pregrado, especializacion, maestria o doctorado."
    }
  ]
}
```

`422` si `fechaCierre` < `fechaInicio`:

```json
{
  "error": "validacion",
  "detalles": [
    {
      "campo": "fechaCierre",
      "mensaje": "La fecha de cierre no puede ser anterior a la fecha de inicio."
    }
  ]
}
```

`422` si `cohortes` o `graduados` es negativo.

### `PUT /api/programas/{id}` (reemplazo completo)

Mismas reglas de validación que `POST` (campo obligatorio → `422`), pero
con una exigencia más (ver `2_spec.md` C5 y Artículo 8): `cohortes` y
`graduados` **también son obligatorios** en el `PUT` — un reemplazo
completo debe declarar todo el estado, incluidos los que en `POST` tenían
default. `fecha_cierre` sigue siendo opcional (se envía `null` para
declararlo vacío). `200` con el objeto actualizado / `422` / `404`.

### `PATCH /api/programas/{id}` (Historia 2)

Body con cualquier subconjunto de campos, p. ej.:

```json
{ "graduados": 1255 }
```

`200 OK`, conservando el resto de campos. Sigue validando la regla de
fechas si se toca alguna de las dos. `404` si el programa no existe o está
inactivo.

### `DELETE /api/programas/{id}` (Historia 3 — retirar)

`204 No Content`. `GET /api/programas/{id}` después responde `404`.
Segundo `DELETE`: `404`. Los datos (incluidos `graduados`) permanecen en
la base de datos (ver `2_spec.md` C1) — la API simplemente deja de
mostrarlos por defecto.

---

## 5. `/api/redes`

### `GET /api/redes?limite=20`

```json
{
  "total": 1,
  "limite": 20,
  "datos": [
    {
      "idr": 1,
      "nombre": "Red Latinoamericana de X",
      "url": null,
      "pais": "Colombia",
      "activo": true
    }
  ]
}
```

### `GET /api/redes/{idr}` → `200` / `404`

### `POST /api/redes`

```json
{
  "nombre": "Red Latinoamericana de X",
  "url": "https://ejemplo.org",
  "pais": "Colombia"
}
```

`201`. `422` si falta `nombre` o `pais` (`url` es opcional, Historia 4).

### `PUT /api/redes/{idr}` → reemplazo completo, `200`/`422`/`404`

### `PATCH /api/redes/{idr}` → corrección parcial, `200`/`404`

### `DELETE /api/redes/{idr}` → `204`, segunda vez `404`

---

## Paginación (Historia 8, transversal)

Ejemplo con límite explícito: `GET /api/programas?limite=5` →

```json
{
  "total": 42,
  "limite": 5,
  "datos": [
    /* 5 elementos */
  ]
}
```

`total` (42) es la cantidad global de programas activos; `datos` solo trae
la página (5). Si hubiera menos de 5 activos, `datos` trae los que haya y
`total` los refleja.

`GET /api/programas?limite=abc` → `422`:

```json
{
  "error": "validacion",
  "detalles": [
    { "campo": "limite", "mensaje": "El límite debe ser un número entero." }
  ]
}
```

`GET /api/programas?limite=0`, `?limite=-1` o `?limite=101` → `422`, ya que
`N` debe estar entre `1` y `100` inclusive (C6):
=======
# Contratos HTTP � v1
Endpoints JSON para TipoDocumento y NivelAcademico.
>>>>>>> origin/rama-sofia
