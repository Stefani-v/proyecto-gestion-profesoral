# PROMPTS.md — v3: Control de acceso

Bitácora de los prompts que **de verdad** se usaron para escribir la v3,
por chat y con IDE agéntico, y de **lo que hubo que corregirle a la IA**.

> Se completa durante la Fase 2. Las entradas de abajo son las reales de la
> elaboración del spec kit; los prompts de implementación se agregan a medida
> que se ejecutan las tareas de `8_tasks.md`. No se entregan solo los
> prompts que funcionaron: las correcciones son la parte más valiosa.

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

## Elaboración del spec kit

### 2026-11-26 — Auditar el documento de conceptos contra el repositorio

Modalidad: IDE agéntico

Documentos leídos: `CONCEPTOS_CONTROL_DE_ACCESO.md`, `Program.cs`,
`GestionProfesoral.Api.csproj`, `db/gestion_profesoral.sql`,
`docs/pruebas_v2.ps1`.

Prompt:

```text
Lee CONCEPTOS_CONTROL_DE_ACCESO.md y contrastalo con el repositorio
proyecto-gestion-profesoral. Para cada uno de los seis conceptos, dime si el
programa ya lo implementa, con evidencia concreta (archivo y línea). No
propongas cambios todavía.
```

Resultado: informe con evidencia de que la API está abierta (cero
`[Authorize]`, cero `JwtBearer`, cero bcrypt, cero endpoints de login, cero
`401`/`403`) y de que `ruta`, `rutarol` y `sp_verificar_acceso_ruta` no
existen en este esquema.

Qué salió mal: nada. La auditoría evitó escribir una spec que asumiera
tablas inexistentes.

Verificación: `Select-String` sobre `db/` y `backend/` sin coincidencias de
`ruta`/`rutarol`; `git status` limpio.

### 2026-11-26 — Escribir `2_spec.md`

Modalidad: IDE agéntico

Documentos leídos: `0_METODOLOGIA.md`, `1_constitution.md`,
`v2_gestion_profesoral/2_spec.md`, `v2_gestion_profesoral/6_contracts.md`.

Prompt:

```text
Escribe docs/spec_kit/versiones/v3_control_acceso/2_spec.md siguiendo el
formato de la v2: propósito, alcance, historias, criterios verificables y
clarificaciones C1..Cn. Cubre los seis conceptos del documento: 401/403,
hash lento con salt, JWT firmado (no cifrado), permisos fuera del token,
RBAC y protección en el servicio. No commitees hasta que lo revise.
```

Resultado: 546 líneas, 10 criterios (el 7 y el 9 con el mismo significado
que les da el material fuente) y 16 clarificaciones.

Qué salió mal: la primera versión dejaba el CRUD de roles sin forma de
asignar permisos, así que un rol nuevo nacía inútil.

Corrección: se agregó `PUT /api/roles/{id}/permisos` y se justificó en C12 y
D-v3-14. También se agregó `activo` a `rol_usuario` y `rutarol` para no
romper el Artículo 4.

Verificación: revisión del usuario; commit `f9fc8a8` después de la
aprobación.

### 2026-11-26 — Plan, research y modelo de datos

Modalidad: IDE agéntico

Documentos leídos: `2_spec.md` de la v3, `3_plan.md` y `5_data_model.md` de
la v2, `db/init.sh`, `docker-compose.yml`, `GestionProfesoral.Api.csproj`.

Prompt:

```text
Con la spec aprobada, escribe 3_plan.md, 4_research.md y 5_data_model.md de
la v3. En el plan incluye el chequeo artículo por artículo de la
constitución. En research, cada decisión con su alternativa descartada. En
el modelo, DDL, semilla, los 18 procedimientos y la frontera BD/API.
```

Resultado: 776 líneas. Se fijaron los dos paquetes nuevos, el orden de
fases, la invariante del último administrador y el contrato de
`sp_verificar_acceso_ruta`.

Qué salió mal: el primer cálculo de `init.sh` dejaba el contrato en 19
tablas y 80 procedimientos, que ya no aplica.

Corrección: 21 tablas y 98 procedimientos, con verificación de semilla de
acceso.

Verificación: conteo manual de las 15 rutas, 28 filas de `rutarol` y 18
procedimientos.

### 2026-11-26 — Contratos, quickstart, tareas y checklist

Modalidad: IDE agéntico

Documentos leídos: `6_contracts.md` y `7_quickstart.md` de la v2,
`8_tasks.md` y `9_checklist.md` de la v2.

Prompt:

```text
Escribe 6_contracts.md, 7_quickstart.md, 8_tasks.md y 9_checklist.md de la
v3. Los contratos deben fijar cuerpos, códigos y errores de cada endpoint
nuevo, incluido el efecto en los endpoints de la v1 y la v2. El quickstart
debe probar el criterio 7 en vivo y el criterio 9 con curl. No inventes
endpoints que no estén en la spec.
```

Resultado: contratos con 18 rutas nuevas, quickstart con smoke test
completo, 30 tareas en 6 fases y checklist firmable.

Qué salió mal: el primer borrador del smoke test usaba `sh -c` con comillas
anidadas para `sqlcmd` y era ilegible.

Corrección: `docker compose exec -T sqlserver ...` directo, aprovechando que
la variable ya existe dentro del contenedor.

Verificación: revisión cruzada contra `2_spec.md` C9-C12 y
`5_data_model.md`.

---

## Prompts de implementación (se completan en la Fase 2)

Cada entrada debe indicar la tarea de `8_tasks.md`, los documentos leídos,
el prompt real, el resultado, qué salió mal y la corrección. Como mínimo se
esperan entradas para: esquema y semilla, procedimientos de acceso, login y
token, middleware y atributos, regresión autenticada, CRUD de usuarios,
CRUD de roles y permisos, pantallas y cierre.

### 2026-11-26 — Fase A: esquema, semilla y procedimientos (tareas 1 a 3)

Modalidad: IDE agéntico

Documentos leídos: `2_spec.md` (C3, C6, C7, C8), `5_data_model.md`,
`6_contracts.md`, `7_quickstart.md`, `db/gestion_profesoral.sql`,
`db/init.sh`, `db/sp_v2_restantes.sql`, `docker-compose.yml`.

Prompt:

```text
si, arranca con la fase A
```

Resultado: se agregaron `ruta`, `rutarol` y `rol_usuario.activo`; la
semilla de 15 rutas, 2 roles, 2 usuarios con hash bcrypt y 28 parejas
rol-ruta; los 18 procedimientos en `db/sp_v3_acceso.sql`; y el contrato de
`db/init.sh` quedó en 21 tablas y 98 procedimientos. Ciclo `down -v` y
`db-init` en verde.

Qué salió mal:

1. `sp_listar_usuarios` usaba el método XML `.value()` y falló al ejecutarse
   con `Msg 1934 ... QUOTED_IDENTIFIER`. El procedimiento se había creado
   desde `sqlcmd`, que trae `QUOTED_IDENTIFIER OFF`.
2. El contrato de `init.sh` solo avisaba si faltaban procedimientos; con la
   v3 incompleta el `db-init` igual terminaba en verde.
3. El bloque de verificación del quickstart expandía `$MSSQL_SA_PASSWORD`
   en el shell del host, donde la variable no existe.

Corrección:

1. `SET ANSI_NULLS ON` y `SET QUOTED_IDENTIFIER ON` al inicio de
   `sp_v3_acceso.sql`, antes del primer `CREATE OR ALTER`.
2. `SP_TOTAL_ESPERADOS=98` pasó a ser fatal, junto con los conteos de
   rutas, usuarios, parejas y hashes.
3. La verificación se ejecuta con `bash -c` dentro del contenedor, que es
   donde vive la variable.

Verificación: `db-init` desde cero reportó `21 tablas, 218 áreas, 98
procedimientos, trigger=1, rutas=15, usuarios=2, rutarol=28`; los dos
hashes son `$2b$` de 60 caracteres; `sp_verificar_acceso_ruta` devolvió
`permitido`, `sin_permiso`, `inactivo` y `desconocido` en los cuatro casos
probados; y las cinco rutas de error (`409` de rol repetido, de último
administrador en tres procedimientos y de ruta inventada) lanzaron
`THROW 50000` sin dejar cambios.

### 2026-11-27 — Fase E: interfaz de acceso (tareas 19 a 24)

Modalidad: IDE agéntico

Documentos leídos: `2_spec.md` (C13), `6_contracts.md`, `frontend/src/App.tsx`,
`frontend/src/services/api.ts`, `frontend/src/config/recursos.ts`.

Prompt:

```text
sí, por favor
```

Resultado: se reescribió `App.tsx` con tres estados (sin sesión, cargando,
con sesión), menú filtrado por los permisos de `/api/yo`, botón Salir y
aviso cuando el usuario no tiene pantallas. Se agregaron `services/sesion.ts`,
`services/autenticacion.ts`, `pages/Login.tsx`, `pages/VistaUsuarios.tsx` y
`pages/VistaRoles.tsx`. `api.ts` inyecta `Authorization: Bearer` y ante un
401 limpia el token y dispara `sesion:expirada`. `vite build` termina sin
errores.

Qué salió mal:

1. `Login` recibía una prop `error` que no estaba declarada en `Props`.
2. `errorLogin` quedó declarado pero sin uso tras quitar la prop.
3. `RolBasico` sin uso en `VistaUsuarios`.
4. `login` importado pero no usado en `Login.tsx`.

Verificación: `npm run build` (tsc + vite) sin errores; login por proxy
devuelve 200; la pantalla de login se sirve en `http://localhost:8034`.

### 2026-11-27 — Fase D: administración de usuarios y roles (tareas 12 a 18)

Modalidad: IDE agéntico

Documentos leídos: `6_contracts.md` (secciones 4, 5, 6), `5_data_model.md`,
`backend/GestionProfesoral.Api/Servicios/AreaServicio.cs`,
`backend/.../Controllers/AreasController.cs`.

Prompt:

```text
sí, vamos por la fase D
```

Resultado: se implementaron los repositorios y servicios de `usuario` y
`rol`, los controladores `UsuariosController`, `RolesController` y
`RutasController`, y las peticiones correspondientes. Las 18 rutas nuevas
del contrato quedaron operativas: CRUD de usuarios (con password en su
propio endpoint), CRUD de roles, asignacion y retiro de roles, y reemplazo
transaccional de permisos.

Qué salió mal:

1. `BCrypt.HashPassword` no existe: el paquete expone `BCrypt.Net.BCrypt`.
2. `SqlException` vive en `Microsoft.Data.SqlClient`, no en
   `System.Data.SqlClient`.
3. `[JsonExtensionData]` requiere `using System.Text.Json.Serialization`.
4. `RequierePermisoAttribute` no se encontraba en los controladores nuevos
   por falta de `using GestionProfesoral.Api.Atributos`.
5. La prueba de "rol en uso -> 409" del smoke test estaba mal secuenciada:
   el rol creado no tenia usuarios asignados, asi que devolvia 204 (correcto).
   Se verifico aparte retirando el rol `gestor` (que si tiene usuarios) → 409.

Verificación: build sin errores; smoke test end-to-end: alta de usuario,
PUT con password → 422, cambio de clave → 204, login con clave nueva OK,
asignar rol → 201, repetido → 409, crear rol, reemplazar permisos (2),
ruta inventada → 422, retirar rol en uso → 409, invariante de
auto-retiro → 409, invariante de ultimo admin → 409, limpieza OK.

### 2026-11-27 — Fase C: regresión autenticada (tareas 10 y 11)

Modalidad: IDE agéntico

Documentos leídos: `7_quickstart.md` (sección de regresión), `docs/pruebas_v2.ps1`,
`6_contracts.md` (códigos 401/403/405).

Prompt:

```text
sí, arranca con la fase C
```

Resultado: `docs/pruebas_v2.ps1` ahora inicia sesión como `admin` al
comienzo y envía `Authorization: Bearer $token` en cada caso; la limpieza
final usa el mismo token. Corrida completa: 97/97 PASS. Muestra anónima de
10 endpoints representativos: todos 401.

Qué salió mal:

1. El primer intento dejó `$script:Token = $null` en la misma línea que
   `$script:Fallos = @()` por un escape `\n` literal en la sustitución.
2. La inserción del bloque de login no se aplicó porque el ancla no coincidió
   exactamente (espacios); se corrigió con un script Python.
3. Tres casos que esperaban 405 (`PUT`/`PATCH` sobre `intereses-futuros` y
   `PUT` sobre `estudios-area`) devolvían 403: el middleware trataba como
   deny-by-default los endpoints generados por el router para
   "405 Method Not Allowed", que no llevan atributo de acceso. Se agregó un
   pase directo cuando `endpoint.DisplayName == "405 HTTP Method Not Supported"`.
4. La prueba de humo de 405 se hizo con un script aparte; el script principal
   ya cubre el caso al correr los 97.

Verificación: `powershell -ExecutionPolicy Bypass -File docs/pruebas_v2.ps1`
→ "Casos: 97 Fallidos: 0 / Todos los casos pasaron."; muestra anónima 10/10
en 401. Commit pendiente.

### 2026-11-27 — Fase B: sesión, token y middleware (tareas 4 a 9)

Modalidad: IDE agéntico

Documentos leídos: `2_spec.md` (C4, C5, C14), `3_plan.md`, `6_contracts.md`,
`7_quickstart.md`, `backend/GestionProfesoral.Api/Program.cs`,
`backend/GestionProfesoral.Api/Controllers/AreasController.cs`,
`backend/.../Repositorios/SqlConnectionFactory.cs`.

Prompt:

```text
sigamos
```

Resultado: se agregaron los paquetes `BCrypt.Net-Next 4.0.3` y
`Microsoft.AspNetCore.Authentication.JwtBearer 10.0.0`; `ConfiguracionJwt`,
`TokenServicio` (HS256, 120 min, sin roles ni permisos en el token),
`AutenticacionServicio` (hash señuelo para usuarios inexistentes),
`AccesoServicio` (`sp_verificar_acceso_ruta` en vivo), `LoginController`,
`YoController`, `ControlAccesoMiddleware` (deny by default) y la validación
de arranque por reflexión. Los 17 controladores de la v1/v2 recibieron su
atributo (`[RequierePermiso]` o `[SoloAutenticado]`). `docker-compose.yml`
pasó a inyectar `JWT_CLAVE`.

Qué salió mal:

1. `BCrypt.HashPassword` no existe: el paquete expone `BCrypt.Net.BCrypt`.
2. `YoRespuesta` y `LoginToken` no se encontraban por falta de `using
   GestionProfesoral.Api.Modelos` en las interfaces.
3. `[AllowAnonymous]` en `LoginController` requería `using
   Microsoft.AspNetCore.Authorization`.
4. El token salía con `nbf` y `aud`/`iss` duplicados porque se agregaban a
   mano además de los parámetros del constructor. Se dejó solo `sub`,
   `unique_name` e `iat` a mano; el constructor agrega `iss`, `aud` y `exp`.

Verificación: `dotnet build` sin errores; barrido de 17 rutas: todas dan
`401` sin token y `200`/`204` con el token de `admin`; el token decodificado
tiene exactamente `sub`, `unique_name`, `iss`, `aud`, `iat`, `exp` y dura
120 minutos; `gestor` accede a `/api/docentes` y `/api/opciones` pero no
a `/api/usuarios` (404 porque esa pantalla es Fase D).
