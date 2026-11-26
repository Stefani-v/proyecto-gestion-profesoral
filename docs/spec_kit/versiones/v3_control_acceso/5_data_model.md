# 5_data_model.md — v3: Control de acceso

Fuente: `db/gestion_profesoral.sql` (esquema provisto por el curso),
`CONCEPTOS_CONTROL_DE_ACCESO.md` y las decisiones de `2_spec.md` /
`4_research.md`.

Este documento describe **el delta de la v3**: las dos tablas nuevas del
acceso, la columna `activo` en la tabla puente `rol_usuario`, la semilla y
los 18 procedimientos. Las 19 tablas de la v1 y la v2 no cambian de
columnas.

## Delta de esquema

| Objeto | Cambio | Tipo final |
| ------ | ------ | ---------- |
| `ruta` | tabla nueva | catálogo de interfaces protegibles |
| `rutarol` | tabla nueva | puente rol ↔ ruta, con `activo` |
| `rol_usuario` | columna nueva | `activo BIT NOT NULL DEFAULT 1` |

`usuario` y `rol` conservan sus columnas. `usuario.password` ya es
`VARCHAR(255)`: alcanza para un hash bcrypt de 60 caracteres y **no se
renombra** (Artículo 6).

## `ruta`

| Columna | Tipo SQL | Reglas |
| ------- | -------- | ------ |
| `id` | `INT IDENTITY(1,1) NOT NULL` | PK; la asigna la base. |
| `clave` | `VARCHAR(100) NOT NULL` | `UNIQUE`. Es el permiso: `interfaz.docentes`. Sin espacios ni mayúsculas. |
| `descripcion` | `VARCHAR(200) NULL` | Texto legible para la pantalla de roles. |
| `activo` | `BIT NOT NULL DEFAULT 1` | Borrado lógico. Una ruta inactiva no autoriza nada. |

El catálogo se siembra por script y **no** se edita por API: la v3 solo lo
lee con `GET /api/rutas` y lo asigna a roles (C12 de la spec).

## `rutarol`

| Columna | Tipo SQL | Reglas |
| ------- | -------- | ------ |
| `rol_id` | `INT NOT NULL` | FK a `rol(id)`. Parte de la PK. |
| `ruta_id` | `INT NOT NULL` | FK a `ruta(id)`. Parte de la PK. |
| `activo` | `BIT NOT NULL DEFAULT 1` | Borrado lógico; reactivable. |

PK `(rol_id, ruta_id)`. Sin `ON DELETE CASCADE`: el borrado es lógico y
nadie elimina filas físicamente.

## `rol_usuario` (modificada)

| Columna | Tipo SQL | Reglas |
| ------- | -------- | ------ |
| `usuario_id` | `INT NOT NULL` | FK a `usuario(id)`. Parte de la PK. |
| `rol_id` | `INT NOT NULL` | FK a `rol(id)`. Parte de la PK. |
| `activo` | `BIT NOT NULL DEFAULT 1` | **Nueva.** Quitar un rol es `activo = 0`; reasignarlo lo reactiva. |

PK `(usuario_id, rol_id)`. Se conservan las FK actuales.

## `usuario` (sin cambios de columnas)

| Columna | Tipo SQL | Reglas de la v3 |
| ------- | -------- | --------------- |
| `id` | `INT IDENTITY(1,1) NOT NULL` | PK. |
| `username` | `VARCHAR(100) NOT NULL UNIQUE` | Identidad del login. 3–100, letras, números, `.`, `-`, `_`. Duplicado → 409. |
| `password` | `VARCHAR(255) NOT NULL` | Guarda el **hash** bcrypt, nunca la clave. No se devuelve ni se edita por `PUT`/`PATCH`. |
| `email` | `VARCHAR(150) NOT NULL UNIQUE` | Formato válido. Duplicado → 409. |
| `nombre_completo` | `VARCHAR(200) NULL` | Opcional; se muestra en la interfaz. |
| `activo` | `BIT DEFAULT 1` | Un usuario inactivo no puede iniciar sesión ni usar un token previo. |
| `fecha_creacion` | `DATETIME DEFAULT GETDATE()` | La asigna la base. |
| `fecha_actualizacion` | `DATETIME DEFAULT GETDATE()` | La actualiza el procedimiento de actualización. |

## `rol` (sin cambios de columnas)

| Columna | Tipo SQL | Reglas de la v3 |
| ------- | -------- | --------------- |
| `id` | `INT IDENTITY(1,1) NOT NULL` | PK. |
| `nombre` | `VARCHAR(100) NOT NULL UNIQUE` | 2–100. Duplicado → 409. |
| `descripcion` | `VARCHAR(MAX) NULL` | Opcional, hasta 500 caracteres. |
| `activo` | `BIT DEFAULT 1` | Borrado lógico; un rol inactivo no autoriza nada. |
| `fecha_creacion` | `DATETIME DEFAULT GETDATE()` | La asigna la base. |

## Semilla

### Rutas (15)

| `clave` | `descripcion` |
| ------- | ------------- |
| `interfaz.areas-conocimiento` | Catálogo de áreas de conocimiento |
| `interfaz.terminos-clave` | Catálogo de términos clave |
| `interfaz.lineas-investigacion` | Catálogo de líneas de investigación |
| `interfaz.programas` | Catálogo de programas académicos |
| `interfaz.redes` | Catálogo de redes académicas |
| `interfaz.docentes` | Docentes y su detalle |
| `interfaz.vinculaciones-docente` | Vinculaciones docente-programa |
| `interfaz.intereses-futuros` | Intereses futuros del docente |
| `interfaz.evaluaciones-docente` | Evaluaciones del docente |
| `interfaz.reconocimientos` | Reconocimientos del docente |
| `interfaz.experiencias` | Experiencias del docente |
| `interfaz.redes-docente` | Redes del docente |
| `interfaz.estudios-realizados` | Estudios, apoyos, becas y áreas del estudio |
| `interfaz.usuarios` | Administración de usuarios y sus roles |
| `interfaz.roles` | Administración de roles y sus permisos |

### Roles (2)

| `nombre` | `descripcion` | Permisos |
| -------- | ------------- | -------- |
| `administrador` | Acceso completo al sistema | Las 15 rutas |
| `gestor` | Gestión académica sin administración de acceso | 13 rutas: todas menos `interfaz.usuarios` e `interfaz.roles` |

### Usuarios (2)

| `username` | Clave de demostración | `nombre_completo` | `email` | Rol |
| ---------- | --------------------- | ----------------- | ------- | --- |
| `admin` | `Admin123!` | Administrador del sistema | `admin@universidad.edu.co` | `administrador` |
| `gestor` | `Gestor123!` | Gestor académico | `gestor@universidad.edu.co` | `gestor` |

La columna `password` guarda el hash bcrypt (costo 11) de esas claves,
escrito **en el script**. Los dos hashes son distintos aunque las claves
fueran iguales: el salt es por fila. Las claves en claro de esta tabla son
documentación de demostración; no existen en la base.

### `rutarol` (28 filas)

15 para `administrador` + 13 para `gestor`. Todas con `activo = 1`.

## Procedimientos (18)

Convención: `sp_<verbo>_<recurso>`, `CREATE OR ALTER`, `SET NOCOUNT ON`,
parámetros `@`. Viven en `db/sp_v3_acceso.sql`.

| Procedimiento | Parámetros | Devuelve |
| ------------- | ---------- | -------- |
| `sp_buscar_usuario_para_login` | `@username` | Una fila: `id`, `username`, `password`, `email`, `nombre_completo`, `activo`. |
| `sp_verificar_acceso_ruta` | `@username`, `@claveRuta` | Una fila: `estado` (`permitido` / `sin_permiso` / `inactivo` / `desconocido`). |
| `sp_listar_permisos_usuario` | `@username` | Filas `clave`, sin repetir, solo activas. |
| `sp_listar_rutas` | — | Filas `id`, `clave`, `descripcion` con `activo = 1`. |
| `sp_listar_usuarios` | `@limite` | Dos result sets: `total` y la página (`id`, `username`, `email`, `nombre_completo`, `fecha_creacion`, `roles`). |
| `sp_consultar_usuario` | `@id` | Dos result sets: la fila del usuario (sin `password`) y sus roles activos (`id`, `nombre`). |
| `sp_crear_usuario` | `@username`, `@password_hash`, `@email`, `@nombre_completo` | La fila creada, sin `password`. |
| `sp_actualizar_usuario` | `@id`, `@username`, `@email`, `@nombre_completo` | La fila actualizada, sin `password`. |
| `sp_eliminar_usuario` | `@id` | `{filas}`. `activo = 0`. |
| `sp_cambiar_password_usuario` | `@id`, `@password_hash` | `{filas}`. |
| `sp_asignar_rol_usuario` | `@usuario_id`, `@rol_id` | `{creado}`: `1` si insertó, `0` si reactivó. Pareja activa → `THROW 50000`. |
| `sp_retirar_rol_usuario` | `@usuario_id`, `@rol_id` | `{filas}`. `activo = 0`. |
| `sp_listar_roles` | `@limite` | Dos result sets: `total` y la página (`id`, `nombre`, `descripcion`, `fecha_creacion`, `usuarios_activos`). |
| `sp_consultar_rol` | `@id` | Dos result sets: la fila del rol y sus permisos (`clave`, `descripcion`). |
| `sp_crear_rol` | `@nombre`, `@descripcion` | La fila creada. |
| `sp_actualizar_rol` | `@id`, `@nombre`, `@descripcion` | La fila actualizada. |
| `sp_eliminar_rol` | `@id` | `{filas}`. `activo = 0`. |
| `sp_reemplazar_permisos_rol` | `@rol_id`, `@claves` | Las claves activas resultantes. `@claves` es una lista separada por comas que se parte con `STRING_SPLIT`. |

Los procedimientos que retiran acceso (`sp_eliminar_usuario`,
`sp_retirar_rol_usuario`, `sp_eliminar_rol` y
`sp_reemplazar_permisos_rol`) comprueban la invariante del último
administrador y lanzan `THROW 50000` si la operación dejaría el sistema sin
ningún usuario activo con `interfaz.usuarios`. El mensaje va en castellano;
el middleware lo traduce a `409`.

`sp_asignar_rol_usuario` y `sp_reemplazar_permisos_rol` trabajan dentro de
una transacción: el primero inserta o reactiva una pareja; el segundo
calcula la diferencia entre lo pedido y lo que hay, inserta o reactiva lo
que falta y retira lo que sobra.

### Índices

No se agregan índices nuevos:

- El recorrido del acceso arranca por `usuario.username` (`UNIQUE`), sigue
  por `rol_usuario` (`PK (usuario_id, rol_id)`), `rol` (`PK`), `rutarol`
  (`PK (rol_id, ruta_id)`) y termina en `ruta.clave` (`UNIQUE`).
- La lista de usuarios se ordena por `id` (PK) y la de roles por `nombre`
  (`UNIQUE`), que ya están cubiertos.
- La tabla completa de rutas tiene 15 filas: cualquier plan de ejecución es
  trivial.

## Frontera base de datos ↔ API

| Responsabilidad | Dónde vive | Por qué |
| --------------- | ---------- | ------- |
| Hashear y verificar contraseñas | API (`UsuarioServicio`, `AutenticacionServicio`) | SQL Server no tiene bcrypt. El repositorio solo recibe el hash. |
| Emitir y validar el token | API (`TokenServicio`, `JwtBearer`) | Es criptografía de la aplicación, no del motor. |
| Decidir `401` vs `403` | API (middleware) | Depende del estado que devuelve el procedimiento y del token, que la base no ve. |
| Resolver la cadena usuario → rol → permiso | Base (`sp_verificar_acceso_ruta`) | Una sola definición del `JOIN`; el repositorio no escribe SQL. |
| Unicidad de `username`, `email` y `nombre` de rol | Base | Restricciones `UNIQUE`; el error 2627 se traduce a `409`. |
| Último administrador activo | Base (procedimientos) | Es una invariante entre tres tablas; verla antes de escribir deja una carrera. |
| Asignar `id` y fechas | Base | `IDENTITY` y `DEFAULT`. |
| Formato de fechas, longitudes y campos obligatorios | API | `422` con `{error, detalles}`, como en la v1 y la v2. |

## Reglas de integridad

1. Una pareja `(rol_id, ruta_id)` existe una sola vez: PK. Retirada
   (`activo = 0`) se puede reactivar; activa no se vuelve a insertar.
2. Una pareja `(usuario_id, rol_id)` existe una sola vez: PK. Misma regla
   de reactivación.
3. Un rol activo con al menos un usuario activo **no se puede retirar**:
   `409`.
4. El sistema siempre conserva al menos un usuario activo cuyo rol activo
   tenga activa la ruta `interfaz.usuarios`: si no, `409`.
5. Un usuario no puede retirarse a sí mismo: lo impide el servicio (`409`),
   porque depende de quién hace la petición.
6. Un usuario inactivo no autentica y su token deja de servir en la
   petición siguiente (`401`).
7. Una ruta o un rol inactivos no autorizan nada: todos los eslabones del
   `JOIN` filtran `activo = 1`.
8. `usuario.password` nunca sale de la base hacia una respuesta; el
   repositorio ni siquiera la selecciona en los listados ni en los
   detalles.
