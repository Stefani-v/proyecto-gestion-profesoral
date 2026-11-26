# 3_plan.md — v3: Control de acceso

## Stack confirmado

**Backend**

- C# · **.NET 10** · ASP.NET Core Web API (el mismo de la v1 y la v2).
- **Dapper** + **SQL Server 2022**.
- Arquitectura por capas, sin excepciones:
  **Controller → Service → Repository → Dapper → procedimiento almacenado →
  SQL Server**.
- Paquetes nuevos, y solo estos dos (Artículo 2: ni uno más sin que la spec
  lo pida):
  - `Microsoft.AspNetCore.Authentication.JwtBearer` **10.0.0**: valida el
    token con las reglas de C4.
  - `BCrypt.Net-Next` **4.0.3**: hash lento con salt (C3).
- El SQL de negocio sigue viviendo en `db/`; los repositorios solo invocan
  procedimientos con `CommandType.StoredProcedure`.

**Frontend**

- **React + TypeScript**, **Vite**, CSS plano (la decisión de Tailwind ya
  está cerrada y no se toca).
- Componentes separados (`components/`, `pages/`, `services/`, `config/`).
- El token viaja en `Authorization: Bearer` y vive en `sessionStorage`
  (C13).

**Docker**

- Los mismos cuatro servicios (`sqlserver`, `db-init`, `api`, `frontend`).
- `docker-compose.yml` agrega `JWT_CLAVE` al entorno de la API; no agrega
  servicios ni puertos.

## Dependencias nuevas y por qué

| Paquete | Para qué | Alternativa descartada |
| ------- | -------- | ---------------------- |
| `Microsoft.AspNetCore.Authentication.JwtBearer` 10.0.0 | Validar firma, emisor, audiencia y vencimiento sin escribir criptografía a mano | Validar el token en un middleware propio: reinventa la librería y es más fácil equivocarse |
| `BCrypt.Net-Next` 4.0.3 | Hash y verificación de contraseñas | Argon2 (`Konscious.Security.Cryptography`): también sirve, pero bcrypt es el que muestra el material fuente y tiene menos configuración que explicar |

No se agrega un ORM, ni un framework de autorización con políticas, ni una
librería de frontend para sesiones: la v3 se resuelve con lo que ya hay.

## Estructura de carpetas (delta sobre la v2)

La estructura de la v2 se conserva. La v3 agrega piezas; no reordena nada.

```
proyecto-gestion-profesoral/
├── db/
│   ├── gestion_profesoral.sql        + tablas ruta y rutarol, activo en
│   │                                   rol_usuario, semilla de acceso
│   ├── sp_v3_acceso.sql              NUEVO: 18 procedimientos de acceso
│   └── init.sh                       + contratos 21 tablas / 98 SPs
├── backend/GestionProfesoral.Api/
│   ├── ControlAcceso/                NUEVO
│   │   ├── RequierePermisoAttribute.cs
│   │   ├── SoloAutenticadoAttribute.cs
│   │   └── ControlAccesoMiddleware.cs
│   ├── Seguridad/                    NUEVO
│   │   ├── OpcionesJwt.cs            clave, minutos, emisor, audiencia
│   │   └── TokenServicio.cs          emite y describe el JWT
│   ├── Controllers/
│   │   ├── LoginController.cs        NUEVO
│   │   ├── YoController.cs           NUEVO
│   │   ├── UsuariosController.cs     NUEVO
│   │   ├── RolesController.cs        NUEVO
│   │   ├── RutasController.cs        NUEVO
│   │   └── (los de la v1 y la v2, cada uno con su atributo)
│   ├── Modelos/
│   │   ├── Usuario.cs                NUEVO
│   │   ├── UsuarioDetalle.cs         NUEVO
│   │   ├── Rol.cs                    NUEVO
│   │   ├── RolDetalle.cs             NUEVO
│   │   ├── Ruta.cs                   NUEVO
│   │   └── (los de la v1 y la v2)
│   ├── Peticiones/
│   │   ├── LoginPeticion.cs          NUEVO
│   │   ├── CrearUsuarioPeticion.cs   NUEVO
│   │   ├── ReemplazarUsuarioPeticion.cs
│   │   ├── ActualizarUsuarioParcialPeticion.cs
│   │   ├── CambiarPasswordPeticion.cs
│   │   ├── CrearRolPeticion.cs
│   │   ├── ReemplazarRolPeticion.cs
│   │   ├── ActualizarRolParcialPeticion.cs
│   │   ├── AsignarRolPeticion.cs
│   │   ├── ReemplazarPermisosPeticion.cs
│   │   └── (las de la v1 y la v2)
│   ├── Servicios/
│   │   ├── IServicioAutenticacion.cs / AutenticacionServicio.cs
│   │   ├── IServicioAcceso.cs        / AccesoServicio.cs
│   │   ├── IServicioUsuario.cs       / UsuarioServicio.cs
│   │   ├── IServicioRol.cs           / RolServicio.cs
│   │   └── (los de la v1 y la v2)
│   ├── Repositorios/
│   │   ├── IRepositorioAutenticacion.cs / AutenticacionRepositorio.cs
│   │   ├── IRepositorioAcceso.cs        / AccesoRepositorio.cs
│   │   ├── IRepositorioUsuario.cs       / UsuarioRepositorio.cs
│   │   ├── IRepositorioRol.cs           / RolRepositorio.cs
│   │   └── (los de la v1 y la v2)
│   ├── Program.cs                    + autenticación, middleware, arranque
│   └── appsettings.json              + Jwt:Minutos (sin clave)
├── frontend/src/
│   ├── pages/
│   │   ├── Login.tsx                 NUEVO
│   │   ├── VistaUsuarios.tsx         NUEVO
│   │   └── VistaRoles.tsx            NUEVO
│   ├── services/
│   │   ├── sesion.ts                 NUEVO: token en sessionStorage
│   │   ├── autenticacion.ts          NUEVO: login y /api/yo
│   │   ├── usuarios.ts               NUEVO
│   │   ├── roles.ts                  NUEVO
│   │   └── api.ts                    + cabecera y manejo de 401
│   ├── modelos/
│   │   ├── sesion.ts                 NUEVO
│   │   ├── usuario.ts                NUEVO
│   │   └── rol.ts                    NUEVO
│   ├── config/
│   │   ├── recursos.ts               + clave de permiso por pestaña
│   │   └── recursos-santiago.ts      + clave de permiso
│   └── App.tsx                       login, sesión y menú filtrado
├── docs/
│   ├── pruebas_v3.ps1                NUEVO
│   └── pruebas_v2.ps1                + login y token
├── docker-compose.yml                + JWT_CLAVE
├── .env / .env.example               + JWT_CLAVE (y se corrigen las claves
│                                       obsoletas DB_CONNECTION/PORT)
└── appsettings                         Jwt:Minutos = 120
```

## Diseño de capas aterrizado

### 1. Base de datos (`db/`)

- `gestion_profesoral.sql` crea las **21 tablas** (19 de la v2 + `ruta` y
  `rutarol`), con `rol_usuario.activo` incluido desde el `CREATE TABLE`.
- Siembra, en el mismo script:
  - 15 filas de `ruta` (C5);
  - roles `administrador` y `gestor`;
  - usuarios `admin` y `gestor` con contraseña **hasheada**;
  - 28 filas de `rutarol`.
- `sp_v3_acceso.sql` define los **18 procedimientos** de C7, C11 y C12, con
  `CREATE OR ALTER`, `SET NOCOUNT ON` y parámetros `@`. Detalle en
  `5_data_model.md`.
- Los procedimientos que pueden romper una regla de negocio lanzan
  `THROW 50000, 'mensaje en castellano', 1`; el middleware lo traduce a
  `409` como en la v2.
- `init.sh` verifica 21 tablas, 98 procedimientos y la semilla de acceso.
- El script es destructivo: la v3 se estrena con `docker compose down -v`
  una vez.

### 2. Repositorios

- Un repositorio por agregado: `Autenticacion`, `Acceso`, `Usuario`, `Rol`.
- **Cero SQL de negocio en C#.** Cada método arma un `CommandDefinition` con
  `CommandType.StoredProcedure` y un objeto anónimo de parámetros.
- `AutenticacionRepositorio` busca el usuario por `username`; **no**
  compara contraseñas: eso ocurre en el servicio, porque SQL Server no sabe
  bcrypt.
- `AccesoRepositorio` llama `sp_verificar_acceso_ruta` y
  `sp_listar_permisos_usuario`; es la única puerta a esas dos consultas.
- `UsuarioRepositorio` y `RolRepositorio` usan `QueryMultipleAsync` en los
  listados (total + página) y en los detalles con dos result sets (fila +
  roles o permisos).
- La asignación de roles y el reemplazo de permisos son transaccionales
  dentro del procedimiento, no en C#.

### 3. Servicios

- `AutenticacionServicio`:
  - valida el body (usuario y clave presentes, C9);
  - busca el usuario; si no existe, verifica contra un hash señuelo y
    responde el mismo `401` (C3);
  - si está inactivo, `401`;
  - compara con bcrypt; si falla, `401`;
  - emite el token con `TokenServicio` y devuelve `token`, `expiraEn` y los
    datos públicos del usuario.
- `AccesoServicio`:
  - `VerificarAsync(username, clave)` traduce el `estado` del
    procedimiento a la decisión (`permitido` / `sin_permiso` /
    `inactivo` / `desconocido`);
  - `PermisosAsync(username)` alimenta `/api/yo`.
- `UsuarioServicio` y `RolServicio`:
  - validan formatos, longitudes y reglas de C11/C12 antes de escribir;
  - hashean la contraseña con bcrypt costo 11 (nunca la pasan en claro al
    repositorio);
  - implementan `PATCH` como lectura + mezcla + actualización completa, sin
    SQL nuevo (mismo molde de la v2);
  - traducen `filas = 0` a `404`;
  - rechazan `password` en `PUT`/`PATCH` del usuario con `422`;
  - dejan que el procedimiento decida las invariantes (último
    administrador) y traducen `THROW 50000` a `409`;
  - validan las claves de permiso contra `GET /api/rutas` antes de
    reemplazar, para responder `422` y no `409`.
- Ningún servicio decide permisos de acceso: eso es del middleware. El
  servicio de usuarios **sí** aplica la regla de negocio del último
  administrador, que no es autorización sino integridad del sistema.

### 4. Controladores

- `LoginController` (`POST /api/login`) con `[AllowAnonymous]`.
- `YoController` (`GET /api/yo`) con `[SoloAutenticado]`.
- `OpcionesController` pasa a `[SoloAutenticado]`.
- `UsuariosController`, `RolesController` y `RutasController` con
  `[RequierePermiso("interfaz.usuarios")]` y
  `[RequierePermiso("interfaz.roles")]`.
- Los 17 controladores de la v1 y la v2 reciben su `[RequierePermiso]` según
  la tabla de C5. No cambia ninguna ruta, ningún body ni ningún código de
  estado existente.
- `POST` → `201` con `Location`; `GET` lista → `200 {total, limite, datos}`
  o `204`; `GET` por id → `200`/`404`; `PUT`/`PATCH` → `200`;
  `DELETE` → `204`; `PUT /password` → `204`; `PUT /permisos` → `200` con el
  conjunto resultante.
- El controlador no conoce SQL ni el motor.

### 5. Autenticación, control de acceso y errores

Orden de la tubería en `Program.cs`:

```
ManejadorErrores
→ UseCors
→ UseAuthentication
→ ControlAcceso
→ CamposSoloLectura
→ Swagger
→ MapControllers
```

- `UseCors` va antes que la autenticación para que el preflight `OPTIONS`
  no exija token.
- `UseAuthentication` valida la firma, el emisor, la audiencia y el
  vencimiento con `TokenValidationParameters` (C4, `ClockSkew = 0`).
- `ControlAccesoMiddleware` lee los metadatos del endpoint:
  - `[AllowAnonymous]` → pasa;
  - sin identidad → `401`;
  - `[RequierePermiso]` → `AccesoServicio.VerificarAsync`; `sin_permiso` →
    `403`, `inactivo`/`desconocido` → `401`;
  - `[SoloAutenticado]` → pasa;
  - sin declaración → `403` (cerrado por defecto).
- **Validación de arranque**: antes de `app.Run()`, la API recorre
  `IActionDescriptorCollectionProvider` y se detiene si algún controlador
  no declara una de las tres formas. Un controlador nuevo no puede quedar
  abierto por olvido.
- `401` y `403` se responden antes de validar el cuerpo (C2): el
  middleware va antes de `CamposSoloLectura`.
- El `401` agrega `WWW-Authenticate: Bearer`; ambos usan el sobre
  `{error, mensaje}` del Artículo 9.
- `ManejadorErroresMiddleware` conserva la traducción de `SqlException`
  (`547`, `2627`, `2601`, `50000` → `409`; el resto → `500`).

### 6. Frontend

- `App.tsx` maneja tres estados: **sin sesión** (login), **cargando**
  (`/api/yo`) y **con sesión** (pestañas filtradas).
- `services/sesion.ts` encapsula `sessionStorage` y notifica la expiración;
  `services/api.ts` agrega `Authorization` y, ante `401`, limpia la sesión y
  vuelve al login. Un `403` no cierra la sesión: muestra el aviso.
- `Login.tsx`: usuario, contraseña, botón Entrar, aviso en castellano si
  falla. No muestra códigos ni jerga.
- El menú se arma con `permisos` de `/api/yo`. Cada entrada de
  `config/recursos.ts` y `config/recursos-santiago.ts` declara su clave; la
  pestaña Estudios usa `interfaz.estudios-realizados`.
- `VistaUsuarios.tsx`: listado con roles, alta y edición, restablecer clave,
  retirar y asignar/quitar roles. `VistaRoles.tsx`: listado, alta y edición,
  retirar y casillas de permisos con `PUT /permisos`.
- El encabezado muestra el usuario conectado y **Salir**.
- Sin pantallas habilitadas: aviso claro y Salir, nunca una pantalla en
  blanco.
- La interfaz no muestra `401`, `403`, `JWT`, nombres de tablas ni siglas.

## Orden de construcción

1. **Fase A — motor cerrado**
   1. Esquema, semilla y 18 procedimientos; `init.sh`; `down -v`.
   2. Verificación SQL de hashes y de la cadena de acceso.
2. **Fase B — sesión**
   1. `TokenServicio`, `AutenticacionServicio`, `POST /api/login`.
   2. `UseAuthentication` y `/api/yo`.
   3. `ControlAccesoMiddleware`, atributos en los 17 controladores y
      validación de arranque.
   4. Cerrar la API: barrido de `401` y `403` con `curl`.
3. **Fase C — regresión**
   1. Adaptar `pruebas_v2.ps1` al login.
   2. Correr los 97 casos y dejarlos en verde antes de seguir.
4. **Fase D — administración**
   1. CRUD de usuarios y su contraseña.
   2. CRUD de roles y `PUT /permisos`.
   3. Asignación de roles a usuarios.
   4. Invariante del último administrador.
5. **Fase E — interfaz**
   1. Login, sesión, cierre y menú filtrado.
   2. Pantalla de usuarios.
   3. Pantalla de roles.
6. **Fase F — cierre**
   1. `pruebas_v3.ps1` completo.
   2. Compilación por Docker, regresión total y `vite build`.
   3. `9_checklist.md` firmado y tag `v3`.

Cada fase termina con algo demostrable: el motor con `sqlcmd`, la sesión con
`curl`, la administración con `curl` y la interfaz en el navegador.

## Chequeo contra la constitución (Compuerta 2)

| Artículo | ¿Lo respeta el plan? | Cómo |
| -------- | -------------------- | ---- |
| 1 — Versiones | Sí | La v3 agrega solo autenticación, autorización y administración de acceso; reportes y dashboard son de la v4. |
| 2 — Stack | Sí | Se conservan C# / .NET 10 / ASP.NET Core + Dapper + SQL Server y React + TS + Vite; solo dos paquetes nuevos, justificados. |
| 2 — SQL en SP | Sí | Los 18 procedimientos nuevos viven en `db/sp_v3_acceso.sql`; los repositorios solo invocan. |
| 3 — Capas | Sí | Controller → Service → Repository → SP, con interfaces; el middleware consume un servicio, no SQL. |
| 4 — Borrado lógico | Sí | Usuarios, roles y las dos tablas puente se retiran con `activo = 0`; no hay borrado físico. |
| 5 — Un solo comando | Sí | `docker compose up -d --build` sigue siendo el arranque; solo se agrega `JWT_CLAVE` al entorno. |
| 6 — BD dada | Sí | Se conservan las 19 tablas; se agregan las dos del acceso y la semilla, versionadas en el script. |
| 7 — Español | Sí | Rutas, mensajes, documentos y comentarios en castellano; identificadores y código en inglés. |
| 8 — Contratos exactos | Sí | `6_contracts.md` fija cada cuerpo, código y error; el middleware respeta el sobre del Artículo 9. |
| 9 — Convenciones | Sí | `sp_*`, camelCase, `{error, mensaje}`, `{error, detalles}`, `409` para integridad y `limite` 1..100. |

**Resultado del chequeo: PASA.** No hace falta enmendar la constitución: la
v3 usa los mismos artículos que la v1 y la v2, y la única deuda abierta
(Tailwind) no se toca en esta versión.
