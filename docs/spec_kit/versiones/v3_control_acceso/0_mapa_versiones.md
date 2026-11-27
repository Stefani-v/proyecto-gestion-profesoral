# Mapa de versiones — Módulo Gestión Profesoral (v3)

> La ruta completa del proyecto. Cada versión se especifica **solo cuando la
> anterior está cerrada**. Este mapa da la dirección; el spec kit de cada
> versión da el detalle. El mapa de la v2 se conserva en
> [`../v2_gestion_profesoral/0_mapa_versiones.md`](../v2_gestion_profesoral/0_mapa_versiones.md).

## Estado actual

| Versión | Qué entrega (acumulativo) | Estado |
| ------- | ------------------------- | ------ |
| v1 | CRUD de las 5 tablas sin clave foránea, API + frontend. | **Cerrada** (tag `v1`) |
| v2 | CRUD de las 11 tablas con clave foránea, todo el CRUD por procedimientos, disparador, desplegables y maestro-detalle. | **Completa**; pendiente el tag y la firma del `9_checklist.md` |
| **v3** | **Autenticación con JWT, sesión, autorización por roles consultada en cada petición y administración de usuarios, roles y permisos.** | **Completa**; pendiente el tag y la firma del `9_checklist.md` ([spec](2_spec.md)) |
| v4 | 10 consultas multitabla, dashboard, imagen corporativa, responsive/PWA y publicación. | Sin especificar |

## Qué tabla entra en qué versión

| Versión | Tablas |
| ------- | ------ |
| v1 | `area_conocimiento` · `termino_clave` · `linea_investigacion` · `programa` · `red` |
| v2 | `docente` · `estudios_realizados` · `docente_departamento` · `intereses_futuros` · `evaluacion_docente` · `reconocimiento` · `experiecia` · `red_docente` · `estudio_ac` · `apoyo_profesoral` · `beca` |
| **v3** | `usuario` · `rol` · `rol_usuario` · **`ruta`** · **`rutarol`** |

Las 19 tablas de la v1 y la v2 existen desde la v1 (Artículo 6). La v3
**agrega** `ruta` y `rutarol`, que no estaban en el esquema provisto, porque
el catálogo de permisos también es un dato del sistema.

## La regla grande de la v3: el permiso se consulta, no se guarda en el token

La v3 no se conforma con emitir un token y mirar el menú. Exige:

1. **Autenticación**: usuario y contraseña; la clave se guarda con bcrypt y
   salt, nunca en claro.
2. **Sesión**: un JWT firmado, no cifrado, con lo mínimo y 120 minutos de
   vigencia.
3. **Autorización**: en **cada** petición, la API recorre
   `usuario → rol_usuario → rol → rutarol → ruta` en el procedimiento
   `sp_verificar_acceso_ruta` y decide `401` o `403`.
4. **Administración**: el CRUD de usuarios, roles y permisos vive en la API
   y está cerrado a quien tenga `interfaz.usuarios` o `interfaz.roles`.

Un permiso quitado a las 09:30 surte efecto a las 09:31, sin esperar a que
venza el token. Esa es la prueba que separa el control real de la
decoración.

## Las tres puertas del acceso

| Puerta | Pregunta | Quién responde | Código |
| ------ | -------- | -------------- | ------ |
| Autenticación | ¿Quién es usted? | `POST /api/login` + bcrypt | `401` si no lo sé |
| Sesión | ¿Lo recuerda? | JWT `Bearer` validado por `UseAuthentication` | `401` si no sirve |
| Autorización | ¿Puede hacer esto? | `sp_verificar_acceso_ruta` en cada petición | `403` si no puede |

El menú es la cuarta pieza y **no es una puerta**: es comodidad. Esconder
una pestaña no protege nada; el `403` del servidor sí.

## La v3 tiene tres fases: motor, sesión y administración

| Fase | Qué entrega | Su compuerta |
| ---- | ----------- | ------------ |
| **Fase A — el motor** | Tablas `ruta`/`rutarol`, `activo` en `rol_usuario`, semilla con hashes y los 18 procedimientos. | El motor reporta 21 tablas, 98 procedimientos y contraseñas hasheadas. |
| **Fase B — la sesión** | Login, token, `/api/yo`, middleware de acceso y atributos en todos los controladores. | Barrido de `401`/`403`: la API está cerrada y la v2 sigue funcionando autenticada. |
| **Fase C — la administración** | CRUD de usuarios y roles, asignación de roles, permisos por rol e invariante del último administrador. | El CRUD completo y la regresión de la v1 y la v2 en verde. |

**Por qué este orden.** Primero se cierra la API, después se agregan las
pantallas que la administran. Al revés, el CRUD de usuarios nacería abierto
y habría que recordar protegerlo después. Y la regresión de la v2 se corre
**antes** de tocar la administración: si la v3 rompió algo, se descubre con
dos endpoints nuevos, no con dieciocho.

## Modelo de permisos

- **15 claves**, una por pantalla (`interfaz.docentes`,
  `interfaz.programas`, `interfaz.usuarios`…).
- **Granularidad por interfaz**, no por verbo: tener `interfaz.docentes`
  habilita leer y escribir docentes. Se documenta como decisión, no como
  olvido (`2_spec.md` C5, `4_research.md` D-v3-9).
- **Tres formas de declarar** un controlador: `[RequierePermiso]`,
  `[SoloAutenticado]` y `[AllowAnonymous]`. Sin declaración, la API no
  arranca y la petición responde `403`.
- **Dos roles sembrados**: `administrador` (15 rutas) y `gestor` (13, sin
  usuarios ni roles). Los roles nuevos nacen sin permisos y se configuran
  desde la pantalla de Roles.

## Qué se entrega al cerrar la v3

- El spec kit completo de esta carpeta (documentos 0 y 2 a 9).
- `db/sp_v3_acceso.sql` con los 18 procedimientos y la semilla de acceso
  dentro de `db/gestion_profesoral.sql`.
- El login, el token, `/api/yo` y el middleware de acceso.
- El CRUD de usuarios y roles, con sus pantallas.
- `docs/pruebas_v3.ps1` y `docs/pruebas_v2.ps1` autenticada.
- La regresión completa de la v1 y la v2.
- El tag `v3` sobre el commit que pasa los 10 criterios.

## Reglas del mapa

1. **No se anticipa nada de una versión futura** (Artículo 1): en la v3 no
   aparece dashboard, reporte ni publicación.
2. **Una versión cerrada no se reabre**: la v1 y la v2 conservan sus
   contratos; lo único nuevo es el `401`/`403` de entrada.
3. **Regresión obligatoria**: al cerrar la v3, los 97 casos de la v1 y la v2
   deben seguir pasando, ahora con token.
4. El repositorio siempre muestra la **versión en curso, funcionando**.
5. **La estructura de la v3 no se toca** una vez aprobada: se repite el
   patrón de capas de la v1 y la v2, no se rediseña.
