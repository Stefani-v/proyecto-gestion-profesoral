# 9_checklist.md — v3: Control de acceso

Cada casilla la marca **una persona del equipo** (no una IA), revisando la
parte que escribió otro integrante. Regla: no se escribe código con esta
lista en rojo.

## Requisitos medibles, únicos y verificables

- [ ] `ruta` y `rutarol` existen, `rol_usuario` tiene `activo`, y el motor
      reporta **21 tablas** (`SELECT COUNT(*) FROM sys.tables`).
- [ ] La semilla tiene **15 rutas**, **2 roles**, **2 usuarios** activos y
      **28 filas** de `rutarol`.
- [ ] `usuario.password` guarda hashes bcrypt de **60 caracteres** que
      empiezan con `$2a$` o `$2b$`; los dos hashes son distintos. Ninguna
      contraseña en claro está en la base.
- [ ] Existen **18 procedimientos** nuevos en `db/sp_v3_acceso.sql` y el
      total del motor es **98** (`sys.procedures`).
- [ ] `sp_verificar_acceso_ruta` devuelve los cuatro estados
      (`permitido`, `sin_permiso`, `inactivo`, `desconocido`) y **todos**
      los eslabones del recorrido filtran `activo = 1`.
- [ ] `POST /api/login` con credenciales correctas responde `200` con
      `token`, `expiraEn` y `usuario`; el token sirve de inmediato.
- [ ] Clave incorrecta, usuario inexistente y usuario inactivo responden
      `401` con **el mismo** mensaje y con `WWW-Authenticate: Bearer`.
- [ ] Un body de login incompleto responde `422` con `{error, detalles}`.
- [ ] El token es HS256, dura **120 minutos**, lleva solo `sub`,
      `unique_name`, `iss`, `aud`, `iat` y `exp`, y **no** lleva roles ni
      permisos.
- [ ] `JWT_CLAVE` llega por entorno, tiene 32 caracteres o más y la API
      **no arranca** si falta. No hay clave real en el repositorio.
- [ ] Cambiar un carácter del token responde `401`; un token vencido
      responde `401`; un token firmado con otra clave responde `401`.
- [ ] Toda ruta bajo `/api/` distinta de `POST /api/login` responde `401`
      sin token, incluidos `/api/opciones` y `/api/yo`.
- [ ] `gestor` recibe `403` en `/api/usuarios`, `/api/roles` y
      `/api/rutas`, y `200`/`204` en las pantallas académicas.
- [ ] **Criterio 7 verificado en vivo**: se quita un rol desde la API y el
      **mismo token** pasa de `200` a `403` en la petición siguiente, sin
      volver a iniciar sesión.
- [ ] **Criterio 9**: `curl` con el token de `gestor` contra
      `/api/usuarios` responde `403`, y la consola del navegador con el
      token de `gestor` imprime `403` en `fetch("/api/usuarios")`.
- [ ] Todos los controladores declaran `[RequierePermiso]`,
      `[SoloAutenticado]` o `[AllowAnonymous]`; quitar una declaración
      impide el arranque de la API.
- [ ] El CRUD de usuarios funciona completo (listar, consultar, crear,
      reemplazar, corregir, retirar, restablecer clave) y nunca devuelve
      `password`.
- [ ] `password` en un `PUT` o `PATCH` de usuario responde `422`; el
      endpoint propio de clave responde `204`.
- [ ] El CRUD de roles funciona completo; un rol con usuarios activos no se
      puede retirar (`409`).
- [ ] `PUT /api/roles/{id}/permisos` reemplaza el conjunto en una sola
      transacción; una clave inventada responde `422`.
- [ ] Asignar un rol ya activo responde `409`; retirarlo y reasignarlo
      responde `200` y reactiva la pareja.
- [ ] El sistema no queda sin administrador: retirar el último usuario
      activo con `interfaz.usuarios` responde `409`, y un usuario no puede
      retirarse a sí mismo (`409`).
- [ ] **Los 97 casos de la v1 y la v2 pasan autenticados como `admin`**,
      con los mismos códigos y cuerpos que antes.
- [ ] Una muestra de diez casos de la v2 sin token responde `401`, nunca
      `200`.
- [ ] `pruebas_v3.ps1` corre completo y cubre login, `401`, `403`, token
      alterado, token vencido, criterio 7, CRUD, invariantes y hashes.
- [ ] La interfaz muestra login sin sesión, guarda el token en
      `sessionStorage`, agrega `Authorization` en cada petición y ante un
      `401` vuelve al login.
- [ ] El menú se arma con `/api/yo`; `gestor` no ve Usuarios ni Roles y
      `admin` sí. El menú no es la protección: el `403` del servidor se
      comprobó aparte.
- [ ] Salir limpia la sesión; un usuario sin pantallas habilitadas ve un
      aviso y puede salir; una API caída muestra un mensaje y no deja la
      pantalla en blanco.
- [ ] La interfaz no muestra `401`, `403`, `JWT`, `PUT`, `PATCH`, nombres
      de tablas ni mensajes del motor.
- [ ] Swagger abre sin token y su botón *Authorize* permite probar un
      endpoint protegido con el token pegado.
- [ ] Ningún repositorio nuevo contiene SQL de negocio: solo
      `CommandType.StoredProcedure` y parámetros `@`.
- [ ] `docker compose up -d --build` desde cero funciona con un solo
      comando y `db-init` termina en verde.
- [ ] `npm run build` (frontend) termina sin errores.

## Compuerta 1 — Clarificaciones

- [ ] Las 16 clarificaciones de `2_spec.md` están escritas y no queda ningún
      `[NECESITA ACLARACIÓN]`.
- [ ] La adaptación del material fuente (`bdfacturas` → este esquema) está
      en C1 y en `4_research.md` D-v3-18.
- [ ] La diferencia `401`/`403` está en C2 y coincide con el middleware.
- [ ] Las reglas de contraseña (C3), token (C4), permisos (C5), esquema
      (C6), procedimiento de acceso (C7), puentes (C8) y contratos (C9-C12)
      están implementadas tal como se escribieron.
- [ ] Lo que queda fuera de alcance está en C16 y no apareció en el código:
      sin refresh token, sin recuperación por correo, sin bloqueo por
      intentos, sin permisos por verbo, sin edición de `ruta` por API.

## Compuerta 2 — Constitución

- [ ] `3_plan.md` fue revisado artículo por artículo contra
      `1_constitution.md` y no hay ninguna fila en rojo.
- [ ] El SQL de negocio está en `db/`, no en los repositorios.
- [ ] El borrado de usuarios, roles y puentes es lógico; no hay `DELETE`
      físico en las tablas del acceso.
- [ ] Las capas se respetan: el middleware consume un servicio; los
      controladores no conocen SQL; los servicios no escriben HTTP.
- [ ] Los mensajes y la documentación están en castellano; el código y los
      identificadores en inglés.
- [ ] No se agregó ningún paquete fuera de los dos justificados en
      `3_plan.md`.

## Antes de cerrar (Compuerta 3, esta misma)

- [ ] El quickstart (`7_quickstart.md`) se corrió de punta a punta en una
      máquina limpia, con `docker compose down -v` incluido.
- [ ] Las dos colecciones de pruebas quedaron en verde
      (`pruebas_v2.ps1` 97/97 y `pruebas_v3.ps1` completa).
- [ ] El criterio 7 se demostró en vivo y quedó registrado en la
      sustentación.
- [ ] El criterio 9 se demostró con `curl` y con la consola del navegador.
- [ ] No hay secretos versionados: `.env` está en `.gitignore`,
      `.env.example` existe y no contiene una clave real.
- [ ] `PROMPTS.md` contiene los prompts reales y las correcciones que se le
      hicieron a la IA.
- [ ] No se reabrió la v1 ni la v2: sus contratos y pantallas siguen
      iguales, salvo el `401`/`403` nuevo.
- [ ] El tag `v3` se crea sobre el commit que pasa esta lista.

## Firma

| Rol | Nombre | Fecha |
| --- | ------ | ----- |
| Revisó y firma |  |  |

**Mientras esta lista tenga casillas sin marcar, la Fase 2 (Construcción)
no debería empezar.**
