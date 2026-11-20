# 6_contracts.md — v2: Gestión Profesoral

Convenciones globales (se conservan las de la v1):

- Todas las respuestas son JSON en **camelCase**.
- Todo listado paginado acepta `?limite=N` (default `20`); `N` entero entre
  `1` y `100`. Fuera de rango o no numérico → `422`. El listado de opciones
  no se pagina: devuelve todos los activos.
- Sobre de listado paginado: `{total, limite, datos}`. `total` es el conteo
  global de activos; `datos` es solo la página. Sin activos → `204 No
  Content`. Las opciones usan solo `{datos}` (sin paginación).
- `activo` y `totalEstudios` **nunca** se envían en los bodies; se manejan
  con `DELETE` y con el disparador, respectivamente. Si aparecen en un
  body → `422` (campo no editable).
- Fechas en `YYYY-MM-DD`.
- Errores: `{error, mensaje}`; validación `{error: "validacion", detalles:
  [{campo, mensaje}]}`.
- `PUT` es reemplazo completo: si falta un campo obligatorio → `422`.
  `PATCH` es parcial: body vacío → `422`; intentar cambiar una clave o un
  campo de solo lectura → `422`.
- `PATCH` y `PUT` sobre un registro retirado → `404`.
- Las claves de las tablas puente y de los uno a uno van en la URL y no
  cambian. En `PUT` de una tabla puente se repiten en el body solo para
  comprobar que coinciden (si no → `422`); manda la URL.
- Los procedimientos de eliminar devuelven `{filas}`; la API traduce
  `filas > 0` a `204` y `filas = 0` a `404`. El cliente nunca ve el cuerpo
  del procedimiento.

Códigos de error de integridad (ver `2_spec.md` C11):

| Situación | Código |
| --------- | ------ |
| Padre inexistente o retirado al crear/modificar un hijo | `409` |
| Pareja repetida en tabla puente | `409` |
| Retirar un maestro con detalle activo | `409` |
| Duplicado de clave (cédula, id, etc.) | `409` |
| Regla de negocio de un `THROW 50000` | `409` |
| Cualquier otro error del motor | `500` |

---

## 1. Opciones para desplegables

### `GET /api/opciones/{recurso}`

`{recurso}` es uno de: `docentes`, `programas`, `areas-conocimiento`,
`terminos-clave`, `redes`, `lineas-investigacion`, `estudios-realizados`.

`200 OK`:

```json
{
  "datos": [
    { "clave": 1017245, "etiqueta": "Ana Torres Gómez" },
    { "clave": 1017999, "etiqueta": "Carlos Pérez" }
  ]
}
```

Solo incluye registros **activos**. Sin opciones → `204`. `{recurso}`
desconocido → `404`:

```json
{
  "error": "no_encontrado",
  "mensaje": "No existe un recurso de opciones con ese nombre."
}
```

Etiquetas por recurso:

| Recurso | Etiqueta |
| ------- | -------- |
| `docentes` | `nombres` + `apellidos` |
| `programas` | `nombre` |
| `areas-conocimiento` | `gran_area · area · disciplina` |
| `terminos-clave` | `termino` |
| `redes` | `nombre` |
| `lineas-investigacion` | `nombre` |
| `estudios-realizados` | `titulo` + `universidad` |

---

## 2. `/api/docentes`

### `GET /api/docentes?limite=20`

`200 OK`:

```json
{
  "total": 1,
  "limite": 20,
  "datos": [
    {
      "cedula": 1017245,
      "nombres": "Ana",
      "apellidos": "Torres Gómez",
      "genero": "F",
      "cargo": "Profesora",
      "fechaNacimiento": "1985-04-12",
      "correo": "ana.torres@universidad.edu.co",
      "telefono": "3001234567",
      "urlCvlac": "https://cvlac.example/ana",
      "fechaActualizacion": "2026-10-22",
      "escalafon": "Asociado",
      "perfil": "Doctora en Educación.",
      "catMinciencia": "Senior",
      "convMinciencia": "Sí",
      "nacionalidad": "Colombiana",
      "lineaInvestigacionPrincipal": 1,
      "totalEstudios": 2,
      "activo": true
    }
  ]
}
```

Sin docentes activos: `204`.

### `GET /api/docentes/{cedula}`

`200 OK` con el docente y **todo su detalle**:

```json
{
  "cedula": 1017245,
  "nombres": "Ana",
  "apellidos": "Torres Gómez",
  "genero": "F",
  "cargo": "Profesora",
  "fechaNacimiento": "1985-04-12",
  "correo": "ana.torres@universidad.edu.co",
  "telefono": "3001234567",
  "urlCvlac": "https://cvlac.example/ana",
  "fechaActualizacion": "2026-10-22",
  "escalafon": "Asociado",
  "perfil": "Doctora en Educación.",
  "catMinciencia": "Senior",
  "convMinciencia": "Sí",
  "nacionalidad": "Colombiana",
  "lineaInvestigacionPrincipal": 1,
  "totalEstudios": 1,
  "activo": true,
  "estudiosRealizados": [
    {
      "id": 10,
      "titulo": "Doctorado en Educación",
      "universidad": "Universidad Nacional",
      "fecha": "2015-11-30",
      "tipo": "doctorado",
      "ciudad": "Bogotá",
      "docente": 1017245,
      "insAcreditada": true,
      "metodologia": "Presencial",
      "perfilEgresado": "Investigador educativo.",
      "pais": "Colombia",
      "activo": true,
      "apoyoProfesoral": {
        "estudios": 10,
        "conApoyo": true,
        "institucion": "Colciencias",
        "tipo": "Beca",
        "activo": true
      },
      "beca": null
    }
  ],
  "evaluacionesDocente": [
    {
      "id": 3,
      "calificacion": 4.5,
      "semestre": "2025-2",
      "docente": 1017245,
      "activo": true
    }
  ],
  "experiencias": [
    {
      "id": 7,
      "nombreCargo": "Docente de planta",
      "institucion": "Universidad Nacional",
      "tipo": "Docencia",
      "fechaInicio": "2010-01-15",
      "fechaFin": null,
      "docente": 1017245,
      "activo": true
    }
  ],
  "reconocimientos": [
    {
      "id": 2,
      "tipo": "Premio",
      "fecha": "2020-06-01",
      "institucion": "Ministerio de Educación",
      "nombre": "Mejor docente",
      "ambito": "Nacional",
      "docente": 1017245,
      "activo": true
    }
  ]
}
```

`404` si no existe o está retirado.

### `POST /api/docentes`

```json
{
  "cedula": 1017245,
  "nombres": "Ana",
  "apellidos": "Torres Gómez",
  "genero": "F",
  "cargo": "Profesora",
  "fechaNacimiento": "1985-04-12",
  "correo": "ana.torres@universidad.edu.co",
  "telefono": "3001234567",
  "urlCvlac": "https://cvlac.example/ana",
  "fechaActualizacion": "2026-10-22",
  "escalafon": "Asociado",
  "perfil": "Doctora en Educación.",
  "catMinciencia": "Senior",
  "convMinciencia": "Sí",
  "nacionalidad": "Colombiana",
  "lineaInvestigacionPrincipal": 1
}
```

`201 Created` con el docente creado (`totalEstudios: 0`, `activo: true`).
`fechaActualizacion` es opcional: si no se envía, se usa la fecha del día.
`lineaInvestigacionPrincipal` puede ser `null`.

`422` si falta un campo obligatorio, si una fecha no es `YYYY-MM-DD`, si
`fechaNacimiento` es futura o si `lineaInvestigacionPrincipal` no es un
entero. `409` si la cédula ya existe (activa o retirada) o si la línea de
investigación no existe/está retirada.

### `PUT /api/docentes/{cedula}`

Mismo body que `POST`, con `fechaActualizacion` **obligatoria** y `cedula`
igual a la de la URL (si difiere → `422`). `200 OK` con el docente
actualizado. `422`/`404`/`409` con las mismas reglas. El detalle **no** se
modifica en este endpoint: tiene sus propias rutas.

### `PATCH /api/docentes/{cedula}`

Cualquier subconjunto de campos editables, por ejemplo:

```json
{ "cargo": "Profesora titular", "catMinciencia": "Senior" }
```

`200 OK` con el docente actualizado. `404` si no existe/está retirado.
`422` si el body está vacío o un valor no cumple las reglas.

### `DELETE /api/docentes/{cedula}`

`204 No Content` si se retira. `404` si ya estaba retirado. `409` si tiene
detalle o asociaciones activas:

```json
{
  "error": "conflicto",
  "mensaje": "No se puede retirar el docente porque tiene información activa asociada."
}
```

---

## 3. Detalle de un docente (endpoints anidados)

Estos endpoints son la vía de la pantalla del maestro para ver y agregar
varios renglones en un solo envío. Las tablas también tienen sus rutas
propias (secciones 4 a 8).

### `GET /api/docentes/{cedula}/estudios-realizados?limite=20`

`200 OK` con el sobre de listado y los estudios del docente (incluidos
`apoyoProfesoral` y `beca`). `204` si no tiene. `404` si el docente no
existe/está retirado.

### `POST /api/docentes/{cedula}/estudios-realizados`

Body:

```json
{
  "filas": [
    {
      "titulo": "Maestría en Educación",
      "universidad": "Universidad de Antioquia",
      "fecha": "2010-06-30",
      "tipo": "maestria",
      "ciudad": "Medellín",
      "insAcreditada": true,
      "metodologia": "Presencial",
      "perfilEgresado": "Magíster en Educación.",
      "pais": "Colombia"
    },
    {
      "titulo": "Especialización en Pedagogía",
      "universidad": "Universidad de Antioquia",
      "fecha": "2008-11-30",
      "tipo": "especializacion",
      "ciudad": "Medellín",
      "insAcreditada": false,
      "metodologia": "Presencial",
      "perfilEgresado": "Especialista en Pedagogía.",
      "pais": "Colombia"
    }
  ]
}
```

`201 Created`:

```json
{
  "datos": [
    { "id": 11, "titulo": "Maestría en Educación", "...": "..." },
    { "id": 12, "titulo": "Especialización en Pedagogía", "...": "..." }
  ]
}
```

Ejemplo recortado: cada elemento de `datos` trae todos los campos del
estudio, como en el `GET`.

- `filas` vacío o ausente → `422`.
- Una fila inválida → `422` y **no se guarda ninguna**.
- El `docente` de cada fila es el de la URL; no se acepta en el body.
- La operación es una sola transacción.

### `GET/POST /api/docentes/{cedula}/evaluaciones-docente`

`GET` devuelve `{total, limite, datos}` con las evaluaciones del docente.
`POST` con lote:

```json
{
  "filas": [
    { "calificacion": 4.5, "semestre": "2025-2" },
    { "calificacion": 4.8, "semestre": "2026-1" }
  ]
}
```

`201` con `{datos: [...]}`. El `docente` sale de la URL. Transacción única.

### `GET/POST /api/docentes/{cedula}/experiencias`

`POST` con lote:

```json
{
  "filas": [
    {
      "nombreCargo": "Docente de planta",
      "institucion": "Universidad Nacional",
      "tipo": "Docencia",
      "fechaInicio": "2010-01-15",
      "fechaFin": null
    }
  ]
}
```

### `GET/POST /api/docentes/{cedula}/reconocimientos`

`POST` con lote:

```json
{
  "filas": [
    {
      "tipo": "Premio",
      "fecha": "2020-06-01",
      "institucion": "Ministerio de Educación",
      "nombre": "Mejor docente",
      "ambito": "Nacional"
    }
  ]
}
```

Los cuatro `POST` anidados responden `201` con `{datos: [...]}`, `422` si
alguna fila es inválida y `409` si el docente no existe/está retirado. Si
una fila falla, no se guarda ninguna.

---

## 4. `/api/estudios-realizados`

### `GET /api/estudios-realizados?limite=20`

`200 OK`:

```json
{
  "total": 1,
  "limite": 20,
  "datos": [
    {
      "id": 10,
      "titulo": "Doctorado en Educación",
      "universidad": "Universidad Nacional",
      "fecha": "2015-11-30",
      "tipo": "doctorado",
      "ciudad": "Bogotá",
      "docente": 1017245,
      "insAcreditada": true,
      "metodologia": "Presencial",
      "perfilEgresado": "Investigador educativo.",
      "pais": "Colombia",
      "activo": true
    }
  ]
}
```

### `GET /api/estudios-realizados/{id}`

`200 OK` con el estudio, más `apoyoProfesoral` y `beca` (objeto o `null`).
`404` si no existe/está retirado.

### `POST /api/estudios-realizados`

```json
{
  "titulo": "Doctorado en Educación",
  "universidad": "Universidad Nacional",
  "fecha": "2015-11-30",
  "tipo": "doctorado",
  "ciudad": "Bogotá",
  "docente": 1017245,
  "insAcreditada": true,
  "metodologia": "Presencial",
  "perfilEgresado": "Investigador educativo.",
  "pais": "Colombia"
}
```

`201 Created` con el estudio (incluye `id`). `422` por campo/fecha/tipo
inválido. `409` si el docente no existe/está retirado.

### `PUT /api/estudios-realizados/{id}`

Reemplazo completo, mismo body que `POST` (sin `id` en el body; el `id` va
en la URL). `200`/`422`/`404`/`409`.

### `PATCH /api/estudios-realizados/{id}`

Cualquier subconjunto de campos editables. `200`/`422`/`404`/`409`.

### `DELETE /api/estudios-realizados/{id}`

`204`; segunda vez `404`. `409` si tiene `apoyo_profesoral`, `beca` o
`estudio_ac` activos:

```json
{
  "error": "conflicto",
  "mensaje": "No se puede retirar el estudio porque tiene información activa asociada."
}
```

---

## 5. `/api/evaluaciones-docente`

### `GET /api/evaluaciones-docente?limite=20`

`200 OK`:

```json
{
  "total": 1,
  "limite": 20,
  "datos": [
    {
      "id": 3,
      "calificacion": 4.5,
      "semestre": "2025-2",
      "docente": 1017245,
      "activo": true
    }
  ]
}
```

### `GET /api/evaluaciones-docente/{id}` → `200` / `404`

### `POST /api/evaluaciones-docente`

```json
{ "calificacion": 4.5, "semestre": "2025-2", "docente": 1017245 }
```

`201`. `422` si falta un campo o `calificacion < 0`. `409` si el docente
no existe/está retirado.

### `PUT /api/evaluaciones-docente/{id}` → `200`/`422`/`404`/`409`

### `PATCH /api/evaluaciones-docente/{id}` → `200`/`422`/`404`/`409`

### `DELETE /api/evaluaciones-docente/{id}` → `204`; segunda vez `404`

---

## 6. `/api/reconocimientos`

### `GET /api/reconocimientos?limite=20`

`200 OK`:

```json
{
  "total": 1,
  "limite": 20,
  "datos": [
    {
      "id": 2,
      "tipo": "Premio",
      "fecha": "2020-06-01",
      "institucion": "Ministerio de Educación",
      "nombre": "Mejor docente",
      "ambito": "Nacional",
      "docente": 1017245,
      "activo": true
    }
  ]
}
```

### `GET /api/reconocimientos/{id}` → `200` / `404`

### `POST /api/reconocimientos`

```json
{
  "tipo": "Premio",
  "fecha": "2020-06-01",
  "institucion": "Ministerio de Educación",
  "nombre": "Mejor docente",
  "ambito": "Nacional",
  "docente": 1017245
}
```

`201`; `422` por campo/fecha; `409` si el docente no existe/está retirado.

### `PUT /api/reconocimientos/{id}` → `200` / `404` / `409` / `422`

### `PATCH /api/reconocimientos/{id}` → `200` / `404` / `409` / `422`

### `DELETE /api/reconocimientos/{id}` → `204` / `404`

---

## 7. `/api/experiencias`

### `GET /api/experiencias?limite=20`

`200 OK`:

```json
{
  "total": 1,
  "limite": 20,
  "datos": [
    {
      "id": 7,
      "nombreCargo": "Docente de planta",
      "institucion": "Universidad Nacional",
      "tipo": "Docencia",
      "fechaInicio": "2010-01-15",
      "fechaFin": null,
      "docente": 1017245,
      "activo": true
    }
  ]
}
```

### `GET /api/experiencias/{id}` → `200` / `404`

### `POST /api/experiencias`

```json
{
  "nombreCargo": "Docente de planta",
  "institucion": "Universidad Nacional",
  "tipo": "Docencia",
  "fechaInicio": "2010-01-15",
  "fechaFin": null,
  "docente": 1017245
}
```

`201`; `422` si `fechaFin < fechaInicio`; `409` si el docente no
existe/está retirado.

### `PUT /api/experiencias/{id}` → `200` / `404` / `409` / `422`

### `PATCH /api/experiencias/{id}` → `200` / `404` / `409` / `422`

### `DELETE /api/experiencias/{id}` → `204` / `404`

---

## 8. `/api/vinculaciones-docente`

Clave compuesta: `{docente}/{programa}`.

### `GET /api/vinculaciones-docente?limite=20`

`200 OK`:

```json
{
  "total": 1,
  "limite": 20,
  "datos": [
    {
      "docente": 1017245,
      "programa": 4,
      "dedicacion": "Tiempo completo",
      "modalidad": "Presencial",
      "fechaIngreso": "2018-01-20",
      "fechaSalida": null,
      "activo": true
    }
  ]
}
```

### `GET /api/vinculaciones-docente/{docente}/{programa}` → `200` / `404`

### `POST /api/vinculaciones-docente`

```json
{
  "docente": 1017245,
  "programa": 4,
  "dedicacion": "Tiempo completo",
  "modalidad": "Presencial",
  "fechaIngreso": "2018-01-20",
  "fechaSalida": null
}
```

`201`. `422` si falta un campo o `fechaSalida < fechaIngreso`. `409` si la
pareja ya existe (activa o retirada) o si el docente/programa no
existe/está retirado.

### `PUT /api/vinculaciones-docente/{docente}/{programa}`

Reemplazo completo; las claves del body deben coincidir con la URL (si no
→ `422`). `200`/`422`/`404`/`409`.

### `PATCH /api/vinculaciones-docente/{docente}/{programa}`

Parcial; no cambia las claves. `200`/`422`/`404`/`409`.

### `DELETE /api/vinculaciones-docente/{docente}/{programa}`

`204`; segunda vez `404`.

---

## 9. `/api/intereses-futuros`

Tabla puente **sin atributos**. Solo `GET`, `POST` y `DELETE`.

### `GET /api/intereses-futuros?limite=20`

`200 OK`:

```json
{
  "total": 1,
  "limite": 20,
  "datos": [
    { "docente": 1017245, "terminoClave": "machine learning", "activo": true }
  ]
}
```

### `GET /api/intereses-futuros/{docente}/{terminoClave}` → `200` / `404`

El término va codificado en la URL.

### `POST /api/intereses-futuros`

```json
{ "docente": 1017245, "terminoClave": "machine learning" }
```

`201`. `409` si la pareja ya existe (activa o retirada) o si el docente o
el término no existe/está retirado.

### `DELETE /api/intereses-futuros/{docente}/{terminoClave}`

`204`; segunda vez `404`.

### `PUT` / `PATCH`

No se exponen: una pareja existe o no existe. El framework responde `405
Method Not Allowed`.

---

## 10. `/api/redes-docente`

Tabla puente **con atributos**. Clave: `{red}/{docente}`.

### `GET /api/redes-docente?limite=20`

`200 OK`:

```json
{
  "total": 1,
  "limite": 20,
  "datos": [
    {
      "red": 1,
      "docente": 1017245,
      "fechaInicio": "2020-02-01",
      "fechaFin": null,
      "actDestacadas": "Participación en congresos.",
      "activo": true
    }
  ]
}
```

### `GET /api/redes-docente/{red}/{docente}` → `200` / `404`

### `POST /api/redes-docente`

```json
{
  "red": 1,
  "docente": 1017245,
  "fechaInicio": "2020-02-01",
  "fechaFin": null,
  "actDestacadas": "Participación en congresos."
}
```

`201`. `422` si falta un campo o `fechaFin < fechaInicio`. `409` si la
pareja ya existe o si la red/docente no existe/está retirado.

### `PUT /api/redes-docente/{red}/{docente}`

Reemplazo completo; claves del body iguales a la URL. `200`/`422`/`404`/
`409`.

### `PATCH /api/redes-docente/{red}/{docente}`

Parcial; no cambia las claves. `200`/`422`/`404`/`409`.

### `DELETE /api/redes-docente/{red}/{docente}`

`204`; segunda vez `404`.

---

## 11. `/api/estudios-area`

Tabla puente **sin atributos**. Clave: `{estudio}/{areaConocimiento}`.
Solo `GET`, `POST` y `DELETE`.

### `GET /api/estudios-area?limite=20`

`200 OK`:

```json
{
  "total": 1,
  "limite": 20,
  "datos": [
    { "estudio": 10, "areaConocimiento": "1A01", "activo": true }
  ]
}
```

### `GET /api/estudios-area/{estudio}/{areaConocimiento}` → `200` / `404`

### `POST /api/estudios-area`

```json
{ "estudio": 10, "areaConocimiento": "1A01" }
```

`201`. `409` si la pareja ya existe o si el estudio/área no
existe/está retirado.

### `DELETE /api/estudios-area/{estudio}/{areaConocimiento}`

`204`; segunda vez `404`.

### `PUT` / `PATCH` → `405 Method Not Allowed`.

---

## 12. `/api/apoyos-profesorales`

Relación uno a uno. Clave: `estudios`.

### `GET /api/apoyos-profesorales?limite=20`

`200 OK`:

```json
{
  "total": 1,
  "limite": 20,
  "datos": [
    {
      "estudios": 10,
      "conApoyo": true,
      "institucion": "Colciencias",
      "tipo": "Beca",
      "activo": true
    }
  ]
}
```

### `GET /api/apoyos-profesorales/{estudios}` → `200` / `404`

### `POST /api/apoyos-profesorales`

```json
{
  "estudios": 10,
  "conApoyo": true,
  "institucion": "Colciencias",
  "tipo": "Beca"
}
```

- Si no existe fila para ese estudio: `201 Created`.
- Si existe una fila **inactiva**: se reactiva y se actualiza; `200 OK`
  con la fila resultante.
- Si ya existe una fila **activa**: `409`.
- `409` si el estudio no existe/está retirado.
- `422` si falta un campo.

### `PUT /api/apoyos-profesorales/{estudios}`

Reemplazo completo del apoyo del estudio. `200`/`422`/`404`/`409`.

### `PATCH /api/apoyos-profesorales/{estudios}`

Parcial. `200`/`422`/`404`/`409`.

### `DELETE /api/apoyos-profesorales/{estudios}`

`204`; segunda vez `404`.

---

## 13. `/api/becas`

Relación uno a uno. Clave: `estudios`.

### `GET /api/becas?limite=20`

`200 OK`:

```json
{
  "total": 1,
  "limite": 20,
  "datos": [
    {
      "estudios": 10,
      "tipo": "Beca completa",
      "institucion": "Universidad Nacional",
      "fechaInicio": "2012-01-15",
      "fechaFin": "2015-11-30",
      "activo": true
    }
  ]
}
```

### `GET /api/becas/{estudios}` → `200` / `404`

### `POST /api/becas`

```json
{
  "estudios": 10,
  "tipo": "Beca completa",
  "institucion": "Universidad Nacional",
  "fechaInicio": "2012-01-15",
  "fechaFin": "2015-11-30"
}
```

Mismas reglas que `apoyos-profesorales`: `201` si es nueva, `200` si
reactiva una inactiva, `409` si ya hay una activa o si el estudio no
existe/está retirado, `422` por campo o `fechaFin < fechaInicio`.

### `PUT /api/becas/{estudios}` → `200` / `404` / `409` / `422`

### `PATCH /api/becas/{estudios}` → `200` / `404` / `409` / `422`

### `DELETE /api/becas/{estudios}` → `204` / `404`

---

## 14. Efecto de la v2 en los endpoints de la v1

Los contratos de la v1 **no cambian** en cuerpos ni sobres, y la regresión
debe dar exactamente lo mismo salvo por una sola regla nueva: un `409`
donde antes había un `204`.

- `DELETE /api/programas/{id}` → `409` si el programa tiene
  `docente_departamento` activo.
- `DELETE /api/redes/{idr}` → `409` si la red tiene `red_docente` activo.
- `DELETE /api/terminos-clave/{termino}` → `409` si el término tiene
  `intereses_futuros` activo.
- `DELETE /api/areas-conocimiento/{id}` → `409` si el área tiene
  `estudio_ac` activo.

Ejemplo:

```json
{
  "error": "conflicto",
  "mensaje": "No se puede retirar el registro porque tiene información activa asociada."
}
```

Esto es coherente con `2_spec.md` C5: no se retira un maestro con detalle
activo. Sin asociaciones, el `DELETE` sigue respondiendo `204` como en la
v1. Por dentro, los cinco recursos de la v1 ahora usan procedimientos
almacenados, pero eso no se ve desde el contrato.

## Paginación (transversal)

Ejemplo: `GET /api/docentes?limite=5`

```json
{
  "total": 42,
  "limite": 5,
  "datos": [
    /* 5 elementos */
  ]
}
```

`total` es global; `datos` es la página. Si hay menos de 5 activos, `datos`
trae los que haya y `total` los refleja.

`GET /api/docentes?limite=abc`, `?limite=0`, `?limite=-1` o
`?limite=101` → `422`:

```json
{
  "error": "validacion",
  "detalles": [
    { "campo": "limite", "mensaje": "El límite debe ser un número entero." }
  ]
}
```

## Errores de integridad — ejemplos

Padre inexistente (`409`):

```json
{
  "error": "conflicto",
  "mensaje": "El docente indicado no existe o está retirado."
}
```

Pareja repetida (`409`):

```json
{
  "error": "conflicto",
  "mensaje": "Esa relación ya existe."
}
```

Maestro con detalle activo (`409`):

```json
{
  "error": "conflicto",
  "mensaje": "No se puede retirar el registro porque tiene información activa asociada."
}
```

Error inesperado (`500`, sin detalles del motor):

```json
{
  "error": "error_interno",
  "mensaje": "Ocurrió un error inesperado al procesar la solicitud."
}
```
