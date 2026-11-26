# 2_spec.md — v3: Control de acceso

## Propósito

Cerrar la API y la interfaz. Hoy cualquier persona que conozca la dirección
lee y escribe todo: no hay login, ni token, ni permiso. La v3 agrega
**autenticación** (usuario y contraseña), **sesión con JWT firmado**,
**autorización por roles consultada en el servidor en cada petición** y el
**CRUD de usuarios, roles y asignaciones**, reservado a quien tenga los
permisos correspondientes. La v1 y la v2 deben seguir funcionando completas,
ahora con sesión.

## Alcance

**Incluye:**

- Las tablas `ruta` y `rutarol` (nuevas) y la columna `activo` en
  `rol_usuario` (ver C6).
- La semilla de rutas, roles, usuarios con contraseña **hasheada** y sus
  asignaciones, dentro de `db/gestion_profesoral.sql` (ver C6).
- Los procedimientos de acceso y el CRUD de `usuario`, `rol`,
  `rol_usuario` y `rutarol` (ver C7, C11 y C12).
- El endpoint de login, la emisión y validación del token y el endpoint
  `/api/yo` (ver C4, C9 y C10).
- El control de acceso en la API: **todo `/api/*` cerrado** salvo el login,
  con `401` y `403` según corresponda (ver C2 y C5).
- La pantalla de login, el manejo de la sesión en el navegador, el menú
  filtrado por permisos y las pantallas de **Usuarios** y **Roles** (ver
  C13).
- Swagger con autenticación Bearer para poder sustentar la demo (C14).
- Las pruebas nuevas y la **regresión autenticada de la v1 y la v2** (C15).

**NO incluye:**

- Refresh tokens, recuperación de contraseña por correo, bloqueo por
  intentos fallidos ni auditoría de accesos (C16).
- Permisos por verbo HTTP (`permiso.crear`, `permiso.eliminar`): el permiso
  es por interfaz (C5).
- Editar el catálogo `ruta` desde la interfaz: se siembra por script y se
  consulta por API (C5, C12).
- Cambio de contraseña por el propio usuario: solo el administrador la
  restablece (C11).
- HTTPS de producción, cookies de sesión, CSRF ni despliegue (C16).
- Consolidar los 80 procedimientos de la v2 en un solo archivo: es deuda de
  la v2 y no se reabre aquí. La v3 agrega su propio `sp_v3_acceso.sql`.
- Reportes, dashboard y publicación (v4).

## Historias de usuario de esta versión

| # | Historia | Recurso(s) |
| - | -------- | ---------- |
| 22 | Iniciar sesión con mi usuario y contraseña | `POST /api/login` |
| 23 | Que la sesión se recuerde entre pantallas mientras trabajo | token |
| 24 | Ver quién soy y qué puedo hacer dentro del sistema | `GET /api/yo` |
| 25 | Ver solo las pantallas que puedo usar | menú |
| 26 | Cerrar sesión cuando termino, y que venza sola si me olvido | frontend |
| 27 | Administrar usuarios: crear, corregir, retirar y restablecer clave | `usuario` |
| 28 | Asignar y quitar roles a un usuario | `rol_usuario` |
| 29 | Administrar roles y decidir a qué interfaces entra cada uno | `rol`, `ruta`, `rutarol` |
| 30 | Que nadie pueda dejar el sistema sin administrador | invariante |
| 31 | Seguir usando la v1 y la v2 completas, ahora con sesión | regresión |

## Criterios de aceptación (consolidados)

Ver `6_contracts.md` para el detalle exacto de cada endpoint. La v3 está
TERMINADA cuando:

1. **Login**: `POST /api/login` con credenciales correctas responde `200`
   con `token` y `expiraEn`; el token sirve de inmediato en
   `Authorization: Bearer`.
2. **Credenciales inválidas**: contraseña incorrecta, usuario inexistente o
   usuario inactivo responden `401` con el **mismo** mensaje. Ningún caso
   devuelve `200`, `404` ni `500`.
3. **Contraseña hasheada**: en `usuario.password` solo hay hashes bcrypt
   (`$2a$`/`$2b$`, 60 caracteres) con salt distinto por usuario. La
   contraseña en claro no está en la base, ni en los logs, ni en ninguna
   respuesta de la API.
4. **Token firmado, no cifrado**: el contenido se puede leer en base64,
   pero cambiar un solo carácter de la cabecera, del contenido o de la
   firma responde `401`. El token no lleva datos privados ni permisos.
5. **Vencimiento**: pasados los 120 minutos el token responde `401`. No hay
   refresh: se vuelve a iniciar sesión.
6. **Todo cerrado**: toda ruta bajo `/api/` distinta de `POST /api/login`
   responde `401` sin token, con token inválido o con token de un usuario
   inactivo. Incluye `/api/opciones` y `/api/yo`.
7. **Permisos fuera del token**: los permisos **no** viajan en el token;
   cada petición consulta la base con `sp_verificar_acceso_ruta`. Quitarle
   un rol a un usuario desde la API surte efecto en la petición siguiente,
   sin volver a iniciar sesión.
8. **403**: con token válido y sin permiso responde `403`; con permiso
   responde `200`. El rol `gestor` recibe `403` en `/api/usuarios` y
   `/api/roles`, y `200` en `/api/docentes`.
9. **La protección está en el servicio**: `curl` con el token de `gestor`
   contra `/api/usuarios` responde `403`, no `200` con datos escondidos por
   el menú. Ningún controlador puede quedar sin declarar su permiso: la API
   **no arranca** si falta.
10. **RBAC administrable y regresión**: el CRUD de usuarios, roles y
    permisos exige `interfaz.usuarios` o `interfaz.roles`; el sistema nunca
    queda sin un usuario activo con `interfaz.usuarios`; y los **97 casos**
    de la v1 y la v2 pasan autenticados como `admin`, con los mismos
    códigos y cuerpos, mientras que los mismos casos sin token responden
    `401`.

## Clarificaciones (Compuerta 1)

Esta sección resuelve toda ambigüedad del material fuente. Nada de lo
siguiente se improvisa en el código sin que primero quede escrito aquí.

### C1 — El material fuente describe otro esquema: se adapta, no se copia

`CONCEPTOS_CONTROL_DE_ACCESO.md` está escrito sobre el repositorio
`bdfacturas`. Las ideas son las mismas; los nombres cambian:

| En el documento (bdfacturas) | En este repositorio |
| ---------------------------- | ------------------- |
| `usuario.contrasena VARCHAR(200)` | `usuario.password VARCHAR(255)`: ya alcanza para un hash de 60 caracteres; **no se renombra** (Artículo 6) |
| Identidad por `usuario.email` | Identidad por `usuario.username`, que ya es `UNIQUE` |
| `rol_usuario.fkemail`, `fkidrol` | `rol_usuario.usuario_id`, `rol_id` (ya existen) |
| `rutarol.fkidrol`, `fkidruta` | `rutarol.rol_id`, `ruta_id` (se crean en la v3) |
| `verificar_acceso_ruta(p_email, p_fkidruta)` | `sp_verificar_acceso_ruta(@username, @claveRuta)` |
| Tablas `ruta` y `rutarol` ya existían | **No existen en este esquema**: se crean y se siembran en la v3 |
| Semilla con contraseñas en claro | La semilla guarda **hashes**, dentro del script |

El documento remite a "los diez criterios de la v3" de `bdfacturas`. Esos
diez criterios son los de esta spec: los números 7 (permisos fuera del
token) y 9 (protección en el servicio) coinciden a propósito.

### C2 — 401 y 403: quién es y qué puede

| Situación | Código | `error` |
| --------- | ------ | ------- |
| No llegó `Authorization: Bearer` | `401` | `no_autenticado` |
| Token malformado, firma inválida o vencido | `401` | `no_autenticado` |
| El usuario del token ya no existe o está inactivo | `401` | `no_autenticado` |
| Credenciales incorrectas en el login | `401` | `no_autenticado` |
| Token válido, permiso ausente | `403` | `prohibido` |
| Ruta `/api/*` sin permiso declarado (defensa en profundidad) | `403` | `prohibido` |

- El `401` lleva la cabecera `WWW-Authenticate: Bearer` (RFC 9110 §15.5.2);
  el `403` no.
- El `401` de login usa **un solo mensaje** para usuario inexistente,
  inactivo y contraseña incorrecta: «Usuario o contraseña incorrectos.» No
  se revela cuál de los tres falló.
- El `403` usa «No tiene permiso para esta operación.» Tampoco revela si el
  recurso existe: primero se autoriza, después se busca.
- **El orden importa**: `401` y `403` se resuelven **antes** de validar el
  cuerpo. Un POST anónimo con JSON inválido a una ruta cerrada responde
  `401`, no `422`.

### C3 — Contraseñas: hash lento con salt

- Algoritmo: **bcrypt** con costo **11** (`BCrypt.Net-Next`, versión 4.0.3).
  Es el hash lento de `CONCEPTOS_CONTROL_DE_ACCESO.md` §2; SHA-256 y MD5
  quedan prohibidos para contraseñas.
- El hash incluye el salt: dos usuarios con la misma clave tienen hashes
  distintos. Se verifica recalculando, nunca desencriptando.
- La API **nunca** devuelve `password` ni su hash, en ningún endpoint, ni lo
  escribe en logs.
- Si el usuario no existe, el servicio verifica igual contra un hash señuelo
  para que el tiempo de respuesta no delate cuentas existentes.
- Reglas de la clave: entre **8 y 72** caracteres (72 es el límite de
  bcrypt). No se exigen mayúsculas, números ni símbolos, y no se fuerza
  rotación periódica (NIST SP 800-63B §5.1.1).
- La semilla se escribe con hashes **en el script SQL**. Está prohibido
  sembrar en claro y "arreglarlo a mano": el siguiente `docker compose down
  -v` devolvería el texto plano.
- La columna `usuario.password` es `VARCHAR(255)`: no requiere cambio de
  tamaño. No se llama `contrasena` (C1).

### C4 — El token: JWT firmado, no cifrado

- Algoritmo **HS256** (HMAC-SHA256) con una clave simétrica compartida.
- Contenido (`payload`), y nada más: `sub` (id del usuario), `unique_name`
  (username), `iss`, `aud`, `iat`, `exp`.
- **Sin roles, sin permisos, sin correo, sin nombre completo, sin
  contraseña.** Lo que va en un JWT se lee sin clave; la firma garantiza que
  nadie lo alteró, no que nadie lo vea.
- Emisor y audiencia: `GestionProfesoral` en ambos. Se validan, junto con
  la firma y el vencimiento. `ClockSkew` = **0** para que la expiración sea
  exacta y verificable.
- Vigencia: **120 minutos**. No hay refresh token.
- La clave llega por variable de entorno `JWT_CLAVE` (mapeada a
  `Jwt:Clave`), con **mínimo 32 caracteres**. La API **se detiene al
  arrancar** si falta o es corta, igual que hoy hace con la cadena de
  conexión. Nunca se escribe en `appsettings.json` ni en el repositorio.
- La firma se lee **solo** de `Authorization: Bearer <token>`. No se acepta
  token por query string ni por cookie.
- `expiraEn` en la respuesta del login es la fecha UTC en ISO 8601
  (`2026-11-26T18:30:00Z`), derivada de `exp`.

### C5 — RBAC y granularidad: un permiso por interfaz

El modelo es el de `CONCEPTOS_CONTROL_DE_ACCESO.md` §4: `usuario` →
`rol_usuario` → `rol` → `rutarol` → `ruta`. El permiso se le da al rol, no
a la persona.

**Las claves de `ruta` son una por pantalla**, no una por verbo:

| Clave | Controladores que protege |
| ----- | ------------------------- |
| `interfaz.areas-conocimiento` | `AreasController` |
| `interfaz.terminos-clave` | `TerminosClaveController` |
| `interfaz.lineas-investigacion` | `LineasInvestigacionController` |
| `interfaz.programas` | `ProgramasController` |
| `interfaz.redes` | `RedesController` |
| `interfaz.docentes` | `DocentesController` y los cuatro controladores anidados de su detalle (`DocenteEstudiosRealizadosController`, `DocenteEvaluacionesController`, `DocenteExperienciasController`, `DocenteReconocimientosController`) |
| `interfaz.vinculaciones-docente` | `VinculacionesDocenteController` |
| `interfaz.intereses-futuros` | `InteresesFuturosController` |
| `interfaz.evaluaciones-docente` | `EvaluacionesDocenteController` |
| `interfaz.reconocimientos` | `ReconocimientosController` |
| `interfaz.experiencias` | `ExperienciasController` |
| `interfaz.redes-docente` | `RedesDocenteController` |
| `interfaz.estudios-realizados` | `EstudiosRealizadosController`, `ApoyosProfesoralesController`, `BecasController`, `EstudiosAreaController` |
| `interfaz.usuarios` | `UsuariosController` |
| `interfaz.roles` | `RolesController` y `RutasController` |

Son **15 claves**. Tener `interfaz.docentes` habilita leer y escribir
docentes: la granularidad por verbo (`permiso.crear`) se descarta para no
sembrar 80 claves que no agregan nada a la demostración (C16).

**Tres formas de declarar un controlador** (una es obligatoria):

| Declaración | Efecto |
| ----------- | ------ |
| `[RequierePermiso("interfaz.x")]` | Exige token válido **y** permiso |
| `[SoloAutenticado]` | Exige token válido, sin permiso: solo `/api/yo` y `/api/opciones` |
| `[AllowAnonymous]` | No exige nada: **solo** `POST /api/login` |

La verificación vive en un **middleware** (`ControlAccesoMiddleware`)
después de `UseAuthentication()`, que lee el endpoint resuelto:

1. `[AllowAnonymous]` → pasa.
2. Sin identidad válida → `401`.
3. `[RequierePermiso]` → llama `sp_verificar_acceso_ruta(username, clave)`;
   `permitido` pasa; `sin_permiso` → `403`; `inactivo`/`desconocido` → `401`.
4. `[SoloAutenticado]` → pasa con token válido.
5. **Sin ninguna de las tres → `403`** (cerrado por defecto), y el arranque
   de la API falla con un mensaje claro. Así un controlador nuevo no puede
   quedar abierto por olvido: el criterio 9 no depende de la memoria de
   nadie.

`GET /api/opciones` no puede llevar una clave fija porque sirve a todas las
pantallas; basta con estar autenticado, y cada pantalla sigue exigiendo su
propio permiso para mostrar datos.

### C6 — Esquema y semilla de la v3

`db/gestion_profesoral.sql` es un script destructivo (`DROP` inicial): la
v3 se carga desde cero con `docker compose down -v`. El esquema cambia así:

```sql
CREATE TABLE ruta (
    id INT IDENTITY(1,1) PRIMARY KEY,
    clave VARCHAR(100) NOT NULL UNIQUE,   -- 'interfaz.docentes'
    descripcion VARCHAR(200),
    activo BIT NOT NULL DEFAULT 1
);

CREATE TABLE rutarol (
    rol_id INT NOT NULL,
    ruta_id INT NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (rol_id, ruta_id),
    FOREIGN KEY (rol_id) REFERENCES rol(id),
    FOREIGN KEY (ruta_id) REFERENCES ruta(id)
);
```

- `rol_usuario` conserva su PK `(usuario_id, rol_id)` y gana
  `activo BIT NOT NULL DEFAULT 1`.
- No se usa `ON DELETE CASCADE` en `rutarol` ni se agrega a `rol_usuario`:
  el borrado es lógico (Artículo 4) y nadie borra filas físicamente.
- **Semilla** (dentro del mismo script):
  - 15 filas en `ruta`, una por clave de C5.
  - Roles `administrador` y `gestor`.
  - Usuarios `admin` (rol `administrador`) y `gestor` (rol `gestor`), ambos
    activos, con contraseñas `Admin123!` y `Gestor123!` **hasheadas**.
  - `administrador` con las 15 rutas; `gestor` con las 13 que no son
    `interfaz.usuarios` ni `interfaz.roles` (28 filas en `rutarol`).
- `db/init.sh` cambia sus contratos: `TABLAS_ESPERADAS` de 19 a **21**;
  `SP_TOTAL_ESPERADOS` de 80 a **98**; y se agregan verificaciones de
  semilla de acceso (`RUTAS_ESPERADAS=15`, `USUARIOS_ESPERADOS=2`) para que
  una carga parcial no termine en verde.
- Los procedimientos nuevos van en `db/sp_v3_acceso.sql`, que `init.sh` ya
  ejecuta por el patrón `sp_*.sql`.
- `.env` y `.env.example` incorporan `JWT_CLAVE`; `docker-compose.yml` la
  pasa a la API como `Jwt__Clave`.

### C7 — `sp_verificar_acceso_ruta`: una consulta por petición

```sql
CREATE OR ALTER PROCEDURE sp_verificar_acceso_ruta
    @username  VARCHAR(100),
    @claveRuta VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    -- Estados: 'permitido' | 'sin_permiso' | 'inactivo' | 'desconocido'
    ...
END
```

Devuelve **una fila con una columna `estado`**:

| `estado` | Significado | Respuesta |
| -------- | ----------- | --------- |
| `desconocido` | No hay usuario con ese `username` | `401` |
| `inactivo` | Existe, pero `usuario.activo = 0` | `401` |
| `sin_permiso` | Usuario activo sin ruta activa por sus roles | `403` |
| `permitido` | Encontró la cadena completa y activa | pasa |

- El `JOIN` es `usuario → rol_usuario → rol → rutarol → ruta`, y **todos**
  los eslabones filtran `activo = 1`.
- Los tres `JOIN` viven en el procedimiento, no en C#. Repetirlos en el
  repositorio dejaría la regla en dos sitios (`CONCEPTOS_CONTROL_DE_ACCESO.md`
  §4).
- Es una sola ida a la base por petición y devuelve el estado completo:
  por eso no hay que consultar el usuario aparte para distinguir `401` de
  `403`.
- `sp_listar_permisos_usuario(@username)` devuelve el conjunto de claves
  activas del usuario y alimenta `/api/yo`.

### C8 — Tablas puente del acceso: borrado lógico y reactivación

`rol_usuario` y `rutarol` son tablas puente con `activo`. Su tratamiento
**difiere a propósito** de la regla de la v2 para las tablas puente (2_spec
C7) y la razón se escribe aquí:

- **Quitar un rol o un permiso es un `UPDATE ... activo = 0`**, no un
  `DELETE` físico (Artículo 4).
- **Volver a asignar la misma pareja la reactiva** (`activo = 1`) y responde
  `200`; no da `409`. En la v2 una pareja retirada quedaba ocupada, pero aquí
  el acceso debe poder quitarse y devolverse: es un permiso, no un vínculo
  histórico. Se conserva la fila como rastro.
- Asignar una pareja que **ya está activa** responde `409`.
- `sp_asignar_rol_usuario` devuelve `{creado}`: `true` si insertó (`201`),
  `false` si reactivó (`200`).

### C9 — Contrato del login

`POST /api/login` — única ruta anónima.

```json
{ "username": "admin", "password": "Admin123!" }
```

`200 OK`:

```json
{
  "token": "eyJhbGciOiJIUzI1NiJ9...",
  "expiraEn": "2026-11-26T18:30:00Z",
  "usuario": {
    "id": 1,
    "username": "admin",
    "nombreCompleto": "Administrador del sistema",
    "email": "admin@universidad.edu.co"
  }
}
```

- `401` si las credenciales no sirven o el usuario está inactivo, con el
  mensaje único de C2.
- `422` si falta `username` o `password`, o vienen vacíos.
- La identidad es `username`; **no** se acepta correo como usuario.
- El login **no** devuelve roles ni permisos: el menú se arma con
  `/api/yo` (C10). Así los permisos no se cachean en el cliente.
- No hay bloqueo por intentos ni captcha (C16).

### C10 — `GET /api/yo`: quién soy y qué puedo hacer

`[SoloAutenticado]`. `200 OK`:

```json
{
  "usuario": { "id": 2, "username": "gestor", "nombreCompleto": "Gestor académico", "email": "gestor@universidad.edu.co" },
  "roles": ["gestor"],
  "permisos": ["interfaz.docentes", "interfaz.programas", "interfaz.estudios-realizados"]
}
```

- `permisos` es el conjunto de claves activas, sin repetir, ordenado.
- Su único consumidor es el **menú**: no autoriza nada. La autorización se
  hace en el servidor en cada petición (C5).
- Refleja la base en el momento de la llamada: si a mitad de sesión le
  quitan un rol, el siguiente `/api/yo` ya no lo muestra y la siguiente
  operación responde `403`.
- Sin token o con usuario inactivo → `401`.

### C11 — CRUD de usuarios

Detalle JSON exacto en `6_contracts.md`. Forma y códigos:

| Método y ruta | Éxito | Errores |
| ------------- | ----- | ------- |
| `GET /api/usuarios?limite=N` | `200 {total, limite, datos}` | `422` límite inválido |
| `GET /api/usuarios/{id}` | `200` usuario con `roles` | `404` |
| `POST /api/usuarios` | `201` + `Location` | `422`, `409` |
| `PUT /api/usuarios/{id}` | `200` | `422`, `404`, `409` |
| `PATCH /api/usuarios/{id}` | `200` | `422`, `404`, `409` |
| `PUT /api/usuarios/{id}/password` | `204` | `422`, `404` |
| `DELETE /api/usuarios/{id}` | `204` | `404`, `409` |
| `POST /api/usuarios/{id}/roles` | `201` creado / `200` reactivado | `404`, `409`, `422` |
| `DELETE /api/usuarios/{id}/roles/{rolId}` | `204` | `404`, `409` |

- Campos: `username` (3–100, solo letras, números, punto, guion y guion
  bajo), `password` (8–72, **solo en el alta y en el endpoint de clave**),
  `email` (formato válido, `UNIQUE`), `nombreCompleto` (opcional, ≤200).
- `password` **nunca** se devuelve y no se acepta en `PUT` ni en `PATCH` del
  usuario: si llega, `422` (campo no editable). Tiene su propio endpoint
  para no obligar a reenviar la clave en cada edición.
- `activo` no se edita: se maneja con `DELETE` (borrado lógico).
- Duplicar `username` o `email` → `409` (error 2627 del motor, como en la v2).
- **Retirarse a sí mismo → `409`**: «No puede retirar su propio usuario.»
- **Invariante**: después de retirar un usuario, de retirarle un rol o de
  cambiar los permisos de un rol, debe quedar **al menos un usuario activo**
  con el permiso `interfaz.usuarios`. Si no, `409` con un mensaje en
  castellano. La regla no depende del nombre del rol: depende del permiso.
- `GET` lista solo activos; `GET` por id, `PUT`, `PATCH` y `DELETE` sobre un
  usuario retirado → `404`.
- El listado incluye los nombres de los roles; el detalle, sus ids para
  poder quitarlos.
- Crear un usuario sin roles es válido: podrá iniciar sesión y verá «No
  tiene pantallas habilitadas» (C13).

### C12 — CRUD de roles y de permisos

| Método y ruta | Éxito | Errores |
| ------------- | ----- | ------- |
| `GET /api/roles?limite=N` | `200 {total, limite, datos}` | `422` |
| `GET /api/roles/{id}` | `200` rol con `permisos` | `404` |
| `POST /api/roles` | `201` + `Location` | `422`, `409` |
| `PUT /api/roles/{id}` | `200` | `422`, `404`, `409` |
| `PATCH /api/roles/{id}` | `200` | `422`, `404`, `409` |
| `DELETE /api/roles/{id}` | `204` | `404`, `409` |
| `PUT /api/roles/{id}/permisos` | `200` con el conjunto resultante | `404`, `422`, `409` |
| `GET /api/rutas` | `200 {datos:[{clave, descripcion}]}` | — |

- Campos del rol: `nombre` (2–100, `UNIQUE`, duplicado → `409`) y
  `descripcion` (opcional, ≤500).
- El listado devuelve además `usuariosActivos`, para que la pantalla avise
  antes de retirar un rol en uso.
- `DELETE` es lógico (`activo = 0`). Si el rol tiene usuarios activos
  asignados → `409`; si no, `204`.
- **`PUT /permisos` reemplaza el conjunto completo**: recibe
  `{ "rutas": ["interfaz.docentes", "interfaz.programas"] }`. Las claves que
  no estaban se insertan o reactivan; las que sobran se retiran
  (`activo = 0`). Todo en una transacción.
- Una clave desconocida o inactiva → `422` (se valida contra `GET
  /api/rutas` antes de escribir).
- `GET /api/rutas` es solo lectura y `[RequierePermiso("interfaz.roles")]`;
  el catálogo `ruta` se edita por script, no por API.
- Un rol recién creado nace **sin permisos**: la pantalla obliga a elegir al
  menos uno antes de guardar, y un rol sin permisos no habilita nada.

### C13 — La sesión en el frontend

- El token se guarda en **`sessionStorage`**, no en `localStorage` ni en una
  cookie: muere al cerrar la pestaña y no viaja sola (sin CSRF). El
  intercambio es `Authorization: Bearer`, igual que en `curl`.
- `services/api.ts` agrega la cabecera en cada petición salvo el login, y
  ante cualquier `401` **limpia la sesión y vuelve al login** sin importar
  la pantalla abierta. El `403` no cierra la sesión: muestra el aviso de
  permiso.
- Al arrancar, si hay token se llama `GET /api/yo`. Si responde `401`, se
  descarta y se muestra el login.
- El menú se arma con `permisos` de `/api/yo`: cada entrada de
  `config/recursos.ts` y `config/recursos-santiago.ts` declara su clave, y
  las pestañas de Usuarios y Roles se agregan solo si el usuario tiene
  `interfaz.usuarios` / `interfaz.roles`.
- **El menú es comodidad, no protección.** Como la aplicación no tiene
  router, no hay URL que escribir a mano en el navegador: el criterio 9 se
  verifica con `curl` contra la API (C15). Si un usuario escribe la ruta de
  la API, el servidor responde `403`.
- El encabezado muestra el usuario conectado y un botón **Salir** que
  limpia `sessionStorage` y vuelve al login.
- Sin pantallas habilitadas se muestra un aviso y el botón Salir; la
  aplicación no queda en blanco.
- La pantalla de Usuarios permite crear, corregir, retirar, restablecer
  clave y asignar o quitar roles. La de Roles permite crear, corregir,
  retirar y marcar permisos con casillas. Ambas hablan en castellano y sin
  jerga (Artículo 7): nunca muestran `401`, `403`, `JWT` ni nombres de
  tablas.

### C14 — Swagger, raíz, CORS y versión

- Swagger incorpora el esquema de seguridad **Bearer**: el botón
  *Authorize* permite pegar el token y probar los endpoints protegidos en la
  sustentación.
- `/` sigue siendo anónimo (no está bajo `/api/`) y cambia su `version` a
  `"v3"`; el título de la interfaz pasa a «Gestión Profesoral — v3».
- La política CORS actual (`WithOrigins(origenFrontend).AllowAnyHeader()
  .AllowAnyMethod()`) ya admite la cabecera `Authorization`; no cambia. El
  preflight `OPTIONS` se responde antes de exigir token.
- Swagger UI (`/swagger`) queda anónimo para poder abrirlo, pero sus
  llamadas a `/api/*` sí exigen token.

### C15 — Pruebas, regresión y verificación manual

- **`docs/pruebas_v3.ps1`** (nuevo) cubre, como mínimo:
  - login correcto, clave incorrecta, usuario inexistente e inactivo;
  - token alterado en un carácter y token **vencido** (el script firma uno
    vencido con la misma `JWT_CLAVE` del `.env`, sin esperar 120 minutos);
  - barrido de `401` sin token sobre una ruta de cada controlador;
  - `403` de `gestor` en usuarios y roles, y `200` en docentes;
  - **criterio 7 en vivo**: `admin` crea un usuario temporal con rol
    `gestor`, ese usuario inicia sesión, `admin` le quita el rol, y el
    **mismo token** pasa de `200` a `403` en la petición siguiente;
  - CRUD de usuarios y roles: alta, duplicado `409`, clave corta `422`,
    retiro lógico, rol con usuarios `409`, reemplazo de permisos;
  - invariante: `admin` no puede retirarse a sí mismo ni dejar el sistema
    sin administrador (`409`);
  - verificación SQL: todas las filas de `usuario.password` empiezan con
    `$2` y la clave en claro no aparece en la base.
- **Regresión v1-v2**: `docs/pruebas_v2.ps1` se adapta para autenticarse
  como `admin` al inicio y enviar el token en cada caso. Los **97 casos**
  deben seguir pasando con los mismos códigos y cuerpos. Además, una
  corrida sin token sobre una muestra representativa debe dar `401`.
- **Criterio 9 manual**: con el token de `gestor`,
  `curl http://localhost:8036/api/usuarios` responde `403`. Queda como ítem
  del `9_checklist.md`, porque es una comprobación de sustentación, no un
  caso automatizable desde el repositorio.
- La compilación se valida con `docker compose build` (no hay SDK .NET
  local).

### C16 — Fuera de alcance / decisiones que NO se resuelven aquí

- **Refresh tokens y sesiones largas**: el token dura 120 minutos y se
  vuelve a iniciar sesión. Renovar es de otra versión.
- **Recuperación de contraseña por correo**: no hay servicio de correo en el
  proyecto; el administrador restablece la clave.
- **Bloqueo por intentos fallidos, rate limiting y captcha**: no se
  implementan. Se documenta como riesgo aceptado en `4_research.md`.
- **Cambio de contraseña por el propio usuario**: solo el administrador
  (C11). El usuario no conoce ni reenvía su clave actual.
- **Permisos por verbo HTTP**: la granularidad es por interfaz (C5).
- **Editar `ruta` desde la interfaz**: el catálogo es semilla; solo se
  asignan permisos a roles.
- **Auditoría de accesos y bitácora de login**: no se pide en el material.
- **Cookies, CSRF y HTTPS de producción**: el entorno de aula es HTTP en
  `localhost`; el token va en cabecera y en `sessionStorage`.
- **Consolidar los 80 procedimientos de la v2**: deuda de la v2; la v3 usa
  su propio `sp_v3_acceso.sql`.
- **Reabrir la v1 o la v2**: no. Solo se adaptan las pruebas para
  autenticarse.
