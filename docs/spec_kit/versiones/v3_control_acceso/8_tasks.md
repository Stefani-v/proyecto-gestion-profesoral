# 8_tasks.md — v3: Control de acceso

Regla: no se avanza de fase con la anterior en rojo. Un commit por fase como
mínimo. Verificar = correr la sección correspondiente de `7_quickstart.md` y
ver el código de estado esperado.

## Fase 0 — Inicio (ya cerrada)

- [x] Leer `CONCEPTOS_CONTROL_DE_ACCESO.md` y contrastarlo con el
      repositorio real.
- [x] Confirmar que la API está abierta: cero `[Authorize]`, cero
      `JwtBearer`, cero bcrypt y cero `401`/`403`.
- [x] Confirmar que `ruta`, `rutarol` y `sp_verificar_acceso_ruta` no
      existen en este esquema.
- [x] Resolver alcance y criterios → `2_spec.md`.

## Fase 1 — Elaboración (ya cerrada al escribir este documento)

- [x] Revisar la constitución: la v3 **no requiere enmienda**; usa los
      artículos 1 a 9 tal como están.
- [x] `0_mapa_versiones.md` de la v3.
- [x] `2_spec.md` con 10 criterios y 16 clarificaciones.
- [x] `3_plan.md` + chequeo de constitución (PASA).
- [x] `4_research.md`, `5_data_model.md`, `6_contracts.md`.
- [x] `7_quickstart.md`, `8_tasks.md` (este documento).
- [ ] `9_checklist.md` firmado → Compuerta 3, **antes de programar**.

## Fase 2 — Construcción

### Fase A — el motor

1. [x] **Esquema y semilla**
   - Editar `db/gestion_profesoral.sql`: `ruta`, `rutarol`,
     `rol_usuario.activo`, 15 rutas, 2 roles, 2 usuarios con hash bcrypt y
     28 filas de `rutarol`.
   - Ajustar `db/init.sh`: 21 tablas, 98 procedimientos, 15 rutas y 2
     usuarios como contrato de carga.
   - Verificar: `docker compose down -v && docker compose up -d --build`;
     `db-init` en verde; `LEFT(password, 4)` empieza con `$2`.

2. [x] **Procedimientos de acceso**
   - Escribir los 18 procedimientos de `5_data_model.md` en
     `db/sp_v3_acceso.sql`.
   - Verificar: `sp_verificar_acceso_ruta` devuelve `permitido` para
     `admin`/`interfaz.usuarios`, `sin_permiso` para
     `gestor`/`interfaz.usuarios` e `inactivo` para un usuario desactivado.

3. [x] **Cierre del motor**
   - Volver a `down -v` y confirmar que el conteo de procedimientos es 98 y
     que las dos contraseñas siguen hasheadas.
   - Verificar: el bloque "Verificación del motor" del quickstart completo.

### Fase B — sesión

4. [x] **Token**
   - `OpcionesJwt` + `TokenServicio`: HS256, `sub`, `unique_name`, `iss`,
     `aud`, `iat`, `exp`; sin roles ni datos privados.
   - Verificar: pegar el token en un decodificador muestra solo esos
     campos, y `expiraEn` está 120 minutos después de `iat`.

5. [x] **Login**
   - `AutenticacionServicio`, `AutenticacionRepositorio` y
     `LoginController` con `[AllowAnonymous]`.
   - Hash señuelo para usuarios inexistentes; mismo `401` para los tres
     casos.
   - Verificar: `200`, `401` (clave mala, usuario inexistente, inactivo) y
     `422` (campo faltante).

6. [x] **Validación del token**
   - `UseAuthentication` con `JwtBearer`, `ClockSkew = 0`, emisor y
     audiencia.
   - Verificar: token alterado, token vencido y token firmado con otra clave
     → `401`.

7. [x] **Declaración de acceso en los controladores**
   - Agregar `[RequierePermiso]` a los 17 controladores de la v1 y la v2
     según C5; `[SoloAutenticado]` a `OpcionesController` y `YoController`.
   - Verificar: `GET /api/docentes` sin token → `401`; con `gestor` →
     `200`/`204`.

8. [x] **Middleware y cierre por defecto**
   - `ControlAccesoMiddleware` + `AccesoServicio` + `GET /api/yo`.
   - Validación de arranque: si un controlador no declara acceso, la API no
     inicia.
   - Verificar: quitar temporalmente un atributo y confirmar que el
     contenedor no arranca; devolverlo y confirmar que arranca.

9. [x] **Barrido de acceso**
   - Probar una ruta de cada controlador sin token (`401`) y con `gestor`
     donde corresponda (`200` o `403`).
   - Verificar: `gestor` recibe `403` en `/api/usuarios`, `/api/roles` y
     `/api/rutas`; `200`/`204` en las pantallas académicas.

### Fase C — regresión (compuerta)

10. [x] **Autenticar la suite de la v2**
    - `docs/pruebas_v2.ps1`: login al inicio, `Authorization` en cada caso,
      limpieza con el mismo token.
    - Verificar: **97/97 PASS**. Si algo falla, no se pasa a la Fase D: la
      v3 rompió la v2.

11. [x] **Muestra anónima**
    - Correr diez casos representativos sin token.
    - Verificar: los diez dan `401` y ninguno `200`.

### Fase D — administración

12. [x] **Usuarios**
    - Repositorio, servicio, controlador, modelos y peticiones de listar,
      consultar, crear, reemplazar, corregir y retirar.
    - Verificar: CRUD completo por `curl`; `409` por duplicado; `404` tras
      retirar; `422` por `password` en `PUT`/`PATCH`.

13. [x] **Contraseña**
    - `PUT /api/usuarios/{id}/password` con bcrypt costo 11.
    - Verificar: `204`; login con la clave nueva `200`; clave corta `422`.

14. [x] **Roles**
    - CRUD completo, `usuariosActivos` en el listado, `permisos` en el
      detalle.
    - Verificar: alta, duplicado `409`, edición, retiro y `404` posterior.

15. [x] **Permisos del rol**
    - `GET /api/rutas` y `PUT /api/roles/{id}/permisos` transaccional.
    - Verificar: reemplazo completo; clave inventada `422`; arreglo vacío
      permitido salvo invariante.

16. [x] **Asignación de roles**
    - `POST` y `DELETE` de `/api/usuarios/{id}/roles`, con reactivación.
    - Verificar: `201` la primera vez, `409` con la pareja activa, `204` al
      retirar, `200` al reasignar.

17. [x] **Invariantes**
    - Retiro del propio usuario y último administrador en los cuatro
      procedimientos que retiran acceso.
    - Verificar: `409` en los dos casos; el sistema sigue usable.

18. [x] **Commit de la fase**
    - Un commit por bloque funcional (usuarios, roles, permisos).

### Fase E — interfaz

19. [x] **Sesión**
    - `services/sesion.ts`, `services/autenticacion.ts` y `api.ts` con
      `Authorization` y manejo de `401`.
    - Verificar: un `401` vuelve al login sin importar la pantalla.

20. [x] **Login y estados de `App`**
    - `Login.tsx`; tres estados (sin sesión, cargando, con sesión).
    - Verificar: credenciales malas muestran un aviso en castellano; las
      buenas abren la aplicación.

21. [x] **Menú filtrado**
    - Clave de permiso en cada entrada de `recursos.ts` y
      `recursos-santiago.ts`; Usuarios y Roles condicionados.
    - Verificar: `gestor` no ve Usuarios ni Roles; `admin` sí.

22. [x] **Usuarios**
    - `VistaUsuarios.tsx`: listado con roles, alta, edición, clave, retiro y
      asignación de roles.
    - Verificar: CRUD desde la pantalla y errores legibles.

23. [x] **Roles**
    - `VistaRoles.tsx`: listado, alta, edición, retiro y casillas de
      permisos.
    - Verificar: guardar permisos y ver el cambio reflejado en `/api/yo`.

24. [x] **Cierre de sesión y casos borde**
    - Botón Salir; usuario sin pantallas habilitadas; API caída.
    - Verificar: los tres casos muestran un mensaje y no dejan la pantalla
      en blanco. `vite build` sin errores.

### Fase F — cierre

25. [x] **`pruebas_v3.ps1`**
    - Login, credenciales inválidas, usuario inactivo, token alterado,
      token vencido firmado por el script, barrido de `401`, `403` de
      gestor, criterio 7 en vivo, CRUD e invariantes, verificación de
      hashes.
    - Verificar: corrida completa en verde.

26. [x] **Corrida limpia**
    - `down -v`, `up --build`, `pruebas_v2.ps1`, `pruebas_v3.ps1`,
      `npm run build`.
    - Verificar: 97/97 + todos los casos de v3 + build sin errores.

27. [x] **Documentación**
    - Actualizar `0_mapa_versiones.md` con la v3 en curso/cerrada.
    - Anotar en `7_quickstart.md` cualquier ajuste real encontrado al correr.
    - Verificar: el quickstart se puede seguir de punta a punta sin ayuda.

### Transversales (aplican a toda la v3)

28. [x] **Sin secretos versionados**
    - `JWT_CLAVE` y `MSSQL_SA_PASSWORD` solo en `.env`; `.env.example` con
      valores de ejemplo; `.env` en `.gitignore`.
    - Verificar: `git grep -i "JWT_CLAVE="` no encuentra un secreto real.

29. [x] **Sin SQL en C#**
    - Revisar los cuatro repositorios nuevos y los existentes tocados.
    - Verificar: solo `CommandType.StoredProcedure` y parámetros `@`.

30. [x] **Mensajes y jerga**
    - Revisar que ningún `401`, `403`, `409` ni error del motor exponga
      nombres de tablas o códigos en la interfaz.
    - Verificar: recorrer los avisos de las pantallas nuevas.

## Fase 3 — Transición

- [ ] `9_checklist.md` revisado y firmado por una persona.
- [ ] Quickstart completo corrido desde cero en máquina limpia
      (`docker compose down -v` y repetir todo).
- [ ] Las dos colecciones de pruebas en verde.
- [ ] Criterio 9 verificado a mano con `curl` y con la consola del
      navegador.
- [ ] Merge a `main` vía PR, tag `v3`, enlaces entregados.
