# 6_contracts.md — v3: Control de acceso

Convenciones globales (se conservan las de la v1 y la v2):

- Todas las respuestas son JSON en **camelCase**.
- Fechas en `YYYY-MM-DD`; fechas y horas en ISO 8601 UTC cuando el campo
  lleva hora (`expiraEn`).
- Todo listado paginado acepta `?limite=N` (default `20`); `N` entero entre
  `1` y `100`. Fuera de rango o no numérico → `422`. El catálogo de rutas no
  se pagina.
- Sobre de listado paginado: `{total, limite, datos}`. `total` es el conteo
  global de activos; `datos` es solo la página. Sin activos → `204 No
  Content`.
- `PUT` es reemplazo completo: si falta un campo obligatorio → `422`.
  `PATCH` es parcial: body vacío → `422`; intentar cambiar una clave o un
  campo de solo lectura → `422`.
- `PUT` y `PATCH` sobre un registro retirado → `404`.
- Errores: `{error, mensaje}`; validación `{error: "validacion", detalles:
  [{campo, mensaje}]}`.
- `password` y `activo` **nunca** se devuelven. `password` tampoco se acepta
  en los bodies de usuario: tiene su propio endpoint.
- Los mensajes van en castellano y no mencionan tablas, columnas,
  `SqlException` ni códigos HTTP.

## Autenticación de las peticiones

Todas las rutas bajo `/api/` exigen:

```
Authorization: Bearer <token>
```

Salvo `POST /api/login`, que es la única anónima. `GET /` y `/swagger`
también son anónimas, pero no están bajo `/api/`.

## Códigos de acceso

| Situación | Código | `error` | Cabecera |
| --------- | ------ | ------- | -------- |
| Falta el token | `401` | `no_autenticado` | `WWW-Authenticate: Bearer` |
| Token malformado, firma inválida o vencido | `401` | `no_autenticado` | `WWW-Authenticate: Bearer` |
| Usuario del token inexistente o inactivo | `401` | `no_autenticado` | `WWW-Authenticate: Bearer` |
| Credenciales incorrectas en el login | `401` | `no_autenticado` | `WWW-Authenticate: Bearer` |
| Token válido sin el permiso de la ruta | `403` | `prohibido` | — |
| Ruta `/api/*` sin declaración de acceso | `403` | `prohibido` | — |

El `401` y el `403` se resuelven **antes** de mirar el cuerpo: un `POST`
anónimo con JSON inválido responde `401`, no `422`. Un `403` tampoco revela
si el recurso existe: primero se autoriza, después se busca.

Códigos de error de integridad (se conservan los de la v2):

| Situación | Código |
| --------- | ------ |
| `username`, `email` o `nombre` de rol duplicado | `409` |
| Rol con usuarios activos al retirarlo | `409` |
| Operación que dejaría el sistema sin administrador | `409` |
| El usuario intenta retirarse a sí mismo | `409` |
| Pareja de rol ya activa | `409` |
| Regla de negocio de un `THROW 50000` | `409` |
| Cualquier otro error del motor | `500` |

---

## 1. `POST /api/login`

Única ruta anónima.

```json
{ "username": "admin", "password": "Admin123!" }
```

`200 OK`:

```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiraEn": "2026-11-26T18:30:00Z",
  "usuario": {
    "id": 1,
    "username": "admin",
    "email": "admin@universidad.edu.co",
    "nombreCompleto": "Administrador del sistema"
  }
}
```

- `token`: JWT HS256 con `sub`, `unique_name`, `iss`, `aud`, `iat` y `exp`.
  No lleva roles ni permisos.
- `expiraEn`: instante de vencimiento en ISO 8601 UTC, calculado a partir de
  `exp` (120 minutos).
- `usuario`: datos públicos; nunca incluye `password`.

`401 Unauthorized` — mismo cuerpo para usuario inexistente, inactivo o
clave incorrecta:

```json
{ "error": "no_autenticado", "mensaje": "Usuario o contraseña incorrectos." }
```

`422 Unprocessable Entity` — falta `username` o `password`, o vienen vacíos:

```json
{
  "error": "validacion",
  "detalles": [
    { "campo": "password", "mensaje": "La contraseña es obligatoria." }
  ]
}
```

---

## 2. `GET /api/yo`

`[SoloAutenticado]`. Devuelve la identidad y los permisos vigentes.

`200 OK`:

```json
{
  "usuario": {
    "id": 2,
    "username": "gestor",
    "email": "gestor@universidad.edu.co",
    "nombreCompleto": "Gestor académico"
  },
  "roles": ["gestor"],
  "permisos": [
    "interfaz.docentes",
    "interfaz.estudios-realizados",
    "interfaz.programas"
  ]
}
```

- `roles`: nombres de los roles activos, sin repetir, ordenados.
- `permisos`: claves activas, sin repetir, orden alfabético. Alimentan el
  menú; **no** autorizan nada por sí solas.
- `401` si el token falta, es inválido, venció o el usuario está inactivo.

---

## 3. `GET /api/rutas`

`[RequierePermiso("interfaz.roles")]`. Catálogo de permisos para la pantalla
de roles. No se pagina.

`200 OK`:

```json
{
  "datos": [
    { "clave": "interfaz.docentes", "descripcion": "Docentes y su detalle" },
    { "clave": "interfaz.roles", "descripcion": "Administración de roles y sus permisos" }
  ]
}
```

Solo incluye rutas activas, en orden alfabético por `clave`. Sin rutas
activas → `204`. El catálogo no se edita por API.

---

## 4. `/api/usuarios`

`[RequierePermiso("interfaz.usuarios")]` en todos los métodos.

### `GET /api/usuarios?limite=20`

`200 OK`:

```json
{
  "total": 2,
  "limite": 20,
  "datos": [
    {
      "id": 1,
      "username": "admin",
      "email": "admin@universidad.edu.co",
      "nombreCompleto": "Administrador del sistema",
      "fechaCreacion": "2026-11-26",
      "roles": ["administrador"]
    },
    {
      "id": 2,
      "username": "gestor",
      "email": "gestor@universidad.edu.co",
      "nombreCompleto": "Gestor académico",
      "fechaCreacion": "2026-11-26",
      "roles": ["gestor"]
    }
  ]
}
```

Ordenado por `id`. Solo usuarios activos. Sin usuarios activos → `204`.
`limite` fuera de `1..100` o no numérico → `422`.

### `GET /api/usuarios/{id}`

`200 OK`:

```json
{
  "id": 1,
  "username": "admin",
  "email": "admin@universidad.edu.co",
  "nombreCompleto": "Administrador del sistema",
  "fechaCreacion": "2026-11-26",
  "roles": [{ "id": 1, "nombre": "administrador" }]
}
```

`404` si no existe o está retirado.

### `POST /api/usuarios`

```json
{
  "username": "maria",
  "password": "ClaveSegura123",
  "email": "maria@universidad.edu.co",
  "nombreCompleto": "María Pérez"
}
```

- `username`: obligatorio, 3–100, letras, números, `.`, `-`, `_`.
- `password`: obligatorio, 8–72 caracteres. Se guarda hasheada; no se
  devuelve.
- `email`: obligatorio, formato válido, único.
- `nombreCompleto`: opcional, hasta 200 caracteres.

`201 Created` + `Location: /api/usuarios/{id}` con el mismo cuerpo que
`GET /api/usuarios/{id}` (`roles: []` si no se le asignó ninguno).

`409` si `username` o `email` ya existen:

```json
{ "error": "conflicto", "mensaje": "Ya existe un usuario con ese nombre de usuario o correo." }
```

### `PUT /api/usuarios/{id}`

```json
{
  "username": "maria",
  "email": "maria@universidad.edu.co",
  "nombreCompleto": "María Pérez Gómez"
}
```

Reemplazo completo de los datos; **no** incluye `password`. Si falta
`username` o `email` → `422`. Si el body trae `password` o `activo` → `422`
con `campo` igual al nombre del campo. `200` con el detalle; `404` si no
existe o está retirado; `409` si duplica.

### `PATCH /api/usuarios/{id}`

Cualquier subconjunto de `username`, `email`, `nombreCompleto`. Body vacío
→ `422`. Mismas reglas de solo lectura y mismos códigos que `PUT`.

### `PUT /api/usuarios/{id}/password`

```json
{ "password": "NuevaClave123" }
```

`204 No Content`. `404` si el usuario no existe o está retirado. `422` si
la clave no cumple 8–72. No exige la clave anterior: lo hace un
administrador.

### `DELETE /api/usuarios/{id}`

Borrado lógico. `204 No Content`.

- `404` si ya estaba retirado.
- `409` si es el propio usuario autenticado:

```json
{ "error": "conflicto", "mensaje": "No puede retirar su propio usuario." }
```

- `409` si dejaría el sistema sin ningún usuario activo con
  `interfaz.usuarios`:

```json
{
  "error": "conflicto",
  "mensaje": "Debe quedar al menos un usuario activo con acceso a la administración de usuarios."
}
```

---

## 5. Roles de un usuario

`[RequierePermiso("interfaz.usuarios")]`.

### `POST /api/usuarios/{id}/roles`

```json
{ "rolId": 2 }
```

- `201 Created` si insertó la pareja:
  `{ "usuarioId": 2, "rolId": 2, "creado": true }`.
- `200 OK` si la pareja existía retirada y la reactivó:
  `{ "usuarioId": 2, "rolId": 2, "creado": false }`.
- `404` si el usuario no existe o está retirado.
- `404` si el rol no existe; `409` si el rol existe pero está retirado.
- `409` si la pareja ya está activa:
  `{ "error": "conflicto", "mensaje": "El usuario ya tiene ese rol." }`.
- `422` si falta `rolId`.

### `DELETE /api/usuarios/{id}/roles/{rolId}`

Borrado lógico de la asignación. `204 No Content`.

- `404` si el usuario no existe o la pareja no está activa.
- `409` si dejaría el sistema sin administrador (mismo mensaje que en
  `DELETE /api/usuarios/{id}`).

---

## 6. `/api/roles`

`[RequierePermiso("interfaz.roles")]` en todos los métodos.

### `GET /api/roles?limite=20`

`200 OK`:

```json
{
  "total": 2,
  "limite": 20,
  "datos": [
    {
      "id": 1,
      "nombre": "administrador",
      "descripcion": "Acceso completo al sistema",
      "fechaCreacion": "2026-11-26",
      "usuariosActivos": 1
    }
  ]
}
```

Ordenado por `nombre`. Solo roles activos. Sin roles activos → `204`.

### `GET /api/roles/{id}`

`200 OK`:

```json
{
  "id": 2,
  "nombre": "gestor",
  "descripcion": "Gestión académica sin administración de acceso",
  "fechaCreacion": "2026-11-26",
  "usuariosActivos": 1,
  "permisos": [
    { "clave": "interfaz.docentes", "descripcion": "Docentes y su detalle" }
  ]
}
```

`404` si no existe o está retirado.

### `POST /api/roles`

```json
{ "nombre": "coordinador", "descripcion": "Coordina programas" }
```

- `nombre`: obligatorio, 2–100, único.
- `descripcion`: opcional, hasta 500 caracteres.

`201 Created` + `Location: /api/roles/{id}` con el detalle y `permisos: []`.
Un rol nace sin permisos. `409` si el nombre ya existe:

```json
{ "error": "conflicto", "mensaje": "Ya existe un rol con ese nombre." }
```

### `PUT /api/roles/{id}` y `PATCH /api/roles/{id}`

Mismos campos que el alta, sin permisos. `PUT` exige `nombre`; `PATCH`
acepta un subconjunto y body vacío → `422`. `200` con el detalle (incluidos
los permisos vigentes); `404` si está retirado; `409` si duplica el nombre.

### `DELETE /api/roles/{id}`

Borrado lógico. `204 No Content`.

- `404` si ya estaba retirado.
- `409` si tiene usuarios activos asignados:

```json
{ "error": "conflicto", "mensaje": "No se puede retirar un rol que tiene usuarios activos." }
```

- `409` si retirarlo dejaría el sistema sin administrador.

### `PUT /api/roles/{id}/permisos`

Reemplaza el conjunto completo de permisos del rol.

```json
{
  "rutas": ["interfaz.docentes", "interfaz.programas", "interfaz.estudios-realizados"]
}
```

- `200 OK` con el detalle del rol y su nuevo `permisos`.
- `404` si el rol no existe o está retirado.
- `422` si falta `rutas` o si alguna clave no existe o está inactiva:

```json
{
  "error": "validacion",
  "detalles": [
    { "campo": "rutas", "mensaje": "La ruta interfaz.inventada no existe o no está activa." }
  ]
}
```

- `409` si dejaría el sistema sin administrador.
- Las claves repetidas en el arreglo se ignoran (no es error).
- Un arreglo vacío retira todos los permisos del rol; es válido salvo que
  rompa la invariante del administrador.
- La operación es transaccional: inserta o reactiva las claves pedidas y
  retira las que sobran, todo o nada.

---

## 7. Efecto de la v3 en los endpoints de la v1 y la v2

- **No cambia ninguna ruta, body ni código de estado de éxito.** Los 97
  casos de la v2 siguen dando lo mismo cuando se envían con el token de
  `admin`.
- Lo único nuevo es que, sin token o sin permiso, la misma petición responde
  `401` o `403` antes de ejecutarse.
- `GET /api/opciones/{recurso}` pasa a exigir token, pero **no** un permiso
  de interfaz: lo consumen todas las pantallas.
- `GET /` sigue anónimo y responde:

```json
{ "servicio": "API Gestión Profesoral", "version": "v3", "documentacion": "/swagger" }
```

---

## 8. Errores de acceso — ejemplos

### Sin token

```bash
curl -i http://localhost:8036/api/docentes
```

```http
HTTP/1.1 401 Unauthorized
WWW-Authenticate: Bearer
Content-Type: application/json

{ "error": "no_autenticado", "mensaje": "Debe iniciar sesión." }
```

### Token válido sin permiso

```bash
curl -i http://localhost:8036/api/usuarios \
  -H "Authorization: Bearer $TOKEN_GESTOR"
```

```http
HTTP/1.1 403 Forbidden
Content-Type: application/json

{ "error": "prohibido", "mensaje": "No tiene permiso para esta operación." }
```

### Token alterado

Cambiar un carácter de la firma, del contenido o de la cabecera produce el
mismo `401` que un token ausente. La API no distingue "malformado" de
"firma inválida" en el mensaje.

### Permiso revocado a mitad de sesión

El mismo token que hace un momento obtenía `200` en `/api/docentes` pasa a
responder `403` en la petición siguiente, sin volver a iniciar sesión. Es la
prueba del criterio 7.

---

## 9. Resumen de rutas nuevas

| Método | Ruta | Permiso | Éxito |
| ------ | ---- | ------- | ----- |
| `POST` | `/api/login` | anónima | `200` |
| `GET` | `/api/yo` | solo autenticado | `200` |
| `GET` | `/api/usuarios` | `interfaz.usuarios` | `200` / `204` |
| `GET` | `/api/usuarios/{id}` | `interfaz.usuarios` | `200` |
| `POST` | `/api/usuarios` | `interfaz.usuarios` | `201` |
| `PUT` | `/api/usuarios/{id}` | `interfaz.usuarios` | `200` |
| `PATCH` | `/api/usuarios/{id}` | `interfaz.usuarios` | `200` |
| `PUT` | `/api/usuarios/{id}/password` | `interfaz.usuarios` | `204` |
| `DELETE` | `/api/usuarios/{id}` | `interfaz.usuarios` | `204` |
| `POST` | `/api/usuarios/{id}/roles` | `interfaz.usuarios` | `201` / `200` |
| `DELETE` | `/api/usuarios/{id}/roles/{rolId}` | `interfaz.usuarios` | `204` |
| `GET` | `/api/roles` | `interfaz.roles` | `200` / `204` |
| `GET` | `/api/roles/{id}` | `interfaz.roles` | `200` |
| `POST` | `/api/roles` | `interfaz.roles` | `201` |
| `PUT` | `/api/roles/{id}` | `interfaz.roles` | `200` |
| `PATCH` | `/api/roles/{id}` | `interfaz.roles` | `200` |
| `DELETE` | `/api/roles/{id}` | `interfaz.roles` | `204` |
| `PUT` | `/api/roles/{id}/permisos` | `interfaz.roles` | `200` |
| `GET` | `/api/rutas` | `interfaz.roles` | `200` / `204` |
