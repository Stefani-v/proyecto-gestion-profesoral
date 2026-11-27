# 5_data_model.md — v2: Gestión Profesoral

Fuente: `db/gestion_profesoral.sql` (esquema provisto por el curso),
`VERSION_2.md` y las decisiones de `2_spec.md` / `4_research.md`.

Este documento describe **el delta de la v2**: las 11 tablas con clave
foránea y los arreglos de esquema. Las 5 tablas de la v1 no cambian de
columnas; solo cambia la forma en que se operan (procedimientos
almacenados).

## Arreglos de esquema de la v2

| Tabla | Cambio | Tipo final |
| ----- | ------ | ---------- |
| `estudios_realizados` | `id` pasa a `IDENTITY` | `INT IDENTITY(1,1) NOT NULL` |
| `red_docente` | `fecha_fin` deja de ser texto | `DATE NULL` |
| `docente` | se corrige el nombre | `nacionalidad VARCHAR(45) NOT NULL` |
| `docente_departamento` | se corrige el nombre de la columna | `programa INT NOT NULL` |
| `docente` | columna nueva derivada | `total_estudios INT NOT NULL DEFAULT 0` |

`activo` ya existe en todas las tablas desde la v1; **no se agrega de
nuevo**.

## `docente`

| Columna | Tipo SQL | Reglas |
| ------- | -------- | ------ |
| `cedula` | `INT NOT NULL` | PK natural; la asigna quien registra. Duplicado → 409. |
| `nombres` | `VARCHAR(60) NOT NULL` | Obligatorio, no vacío. |
| `apellidos` | `VARCHAR(60) NOT NULL` | Obligatorio, no vacío. |
| `genero` | `VARCHAR(12) NOT NULL` | Obligatorio. |
| `cargo` | `VARCHAR(30) NOT NULL` | Obligatorio. |
| `fecha_nacimiento` | `DATE NOT NULL` | Obligatoria; `<= hoy` (422 si es futura). |
| `correo` | `VARCHAR(70) NOT NULL` | Obligatorio. |
| `telefono` | `VARCHAR(20) NOT NULL` | Obligatorio. |
| `url_cvlac` | `VARCHAR(128) NOT NULL` | Obligatoria. |
| `fecha_actualizacion` | `DATE NOT NULL` | `POST` sin valor → hoy; `PUT` obligatoria; `PATCH` conserva. |
| `escalafon` | `VARCHAR(45) NOT NULL` | Obligatorio. |
| `perfil` | `VARCHAR(MAX) NOT NULL` | Obligatorio. |
| `cat_minciencia` | `VARCHAR(45) NULL` | Opcional. |
| `conv_minciencia` | `VARCHAR(45) NOT NULL` | Obligatorio. |
| `nacionalidad` | `VARCHAR(45) NOT NULL` | Obligatoria (nombre corregido). |
| `linea_investigacion_principal` | `INT NULL` | FK opcional a `linea_investigacion(id)`. Desplegable con «(ninguna)» → `null`. |
| `total_estudios` | `INT NOT NULL DEFAULT 0` | Derivado; lo mantiene el disparador. **No editable por el cliente.** |
| `activo` | `BIT NOT NULL DEFAULT 1` | Borrado lógico. |

## `estudios_realizados`

| Columna | Tipo SQL | Reglas |
| ------- | -------- | ------ |
| `id` | `INT IDENTITY(1,1) NOT NULL` | PK; la asigna la base. |
| `titulo` | `VARCHAR(45) NOT NULL` | Obligatorio. |
| `universidad` | `VARCHAR(50) NOT NULL` | Obligatoria. |
| `fecha` | `DATE NOT NULL` | Obligatoria, `YYYY-MM-DD`. |
| `tipo` | `VARCHAR(45) NOT NULL` | Obligatorio; `pregrado`, `especializacion`, `maestria` o `doctorado` (422 si otro). |
| `ciudad` | `VARCHAR(45) NOT NULL` | Obligatoria. |
| `docente` | `INT NOT NULL` | FK a `docente(cedula)`. Obligatoria; padre inexistente → 409. |
| `ins_acreditada` | `TINYINT NOT NULL` | Booleano (0/1); la API lo expone como `insAcreditada: true/false`. |
| `metodologia` | `VARCHAR(45) NOT NULL` | Obligatoria. |
| `perfil_egresado` | `VARCHAR(MAX) NOT NULL` | Obligatorio. |
| `pais` | `VARCHAR(45) NOT NULL` | Obligatorio. |
| `activo` | `BIT NOT NULL DEFAULT 1` | Borrado lógico. |

Es el maestro de `apoyo_profesoral`, `beca` y `estudio_ac`, y el detalle de
`docente`.

## `docente_departamento` (ruta `/api/vinculaciones-docente`)

| Columna | Tipo SQL | Reglas |
| ------- | -------- | ------ |
| `docente` | `INT NOT NULL` | PK/FK a `docente(cedula)`. |
| `programa` | `INT NOT NULL` | PK/FK a `programa(id)` (antes `departamento`). |
| `dedicacion` | `VARCHAR(15) NOT NULL` | Obligatoria. |
| `modalidad` | `VARCHAR(45) NOT NULL` | Obligatoria. |
| `fecha_ingreso` | `DATE NOT NULL` | Obligatoria. |
| `fecha_salida` | `DATE NULL` | Opcional; si existe, `>= fecha_ingreso` (422). |
| `activo` | `BIT NOT NULL DEFAULT 1` | Borrado lógico. |

PK compuesta (`docente`, `programa`). Repetir la pareja → 409.

## `intereses_futuros`

| Columna | Tipo SQL | Reglas |
| ------- | -------- | ------ |
| `docente` | `INT NOT NULL` | PK/FK a `docente(cedula)`. |
| `termino_clave` | `NVARCHAR(150) NOT NULL` | PK/FK a `termino_clave(termino)`. |
| `activo` | `BIT NOT NULL DEFAULT 1` | Borrado lógico. |

Tabla puente **sin atributos editables**. No expone `PUT` ni `PATCH`.
Repetir la pareja → 409.

## `evaluacion_docente`

| Columna | Tipo SQL | Reglas |
| ------- | -------- | ------ |
| `id` | `INT IDENTITY(1,1) NOT NULL` | PK. |
| `calificacion` | `REAL NOT NULL` | Obligatoria; `>= 0` (422 si negativa). Sin tope superior documentado (C20). |
| `semestre` | `VARCHAR(45) NOT NULL` | Obligatorio. |
| `docente` | `INT NOT NULL` | FK a `docente(cedula)`; padre inexistente → 409. |
| `activo` | `BIT NOT NULL DEFAULT 1` | Borrado lógico. |

Detalle de `docente`.

## `reconocimiento`

| Columna | Tipo SQL | Reglas |
| ------- | -------- | ------ |
| `id` | `INT IDENTITY(1,1) NOT NULL` | PK. |
| `tipo` | `VARCHAR(45) NOT NULL` | Obligatorio. |
| `fecha` | `DATE NOT NULL` | Obligatoria. |
| `institucion` | `VARCHAR(45) NOT NULL` | Obligatoria. |
| `nombre` | `VARCHAR(45) NOT NULL` | Obligatorio. |
| `ambito` | `VARCHAR(45) NOT NULL` | Obligatorio. |
| `docente` | `INT NOT NULL` | FK a `docente(cedula)`; padre inexistente → 409. |
| `activo` | `BIT NOT NULL DEFAULT 1` | Borrado lógico. |

Detalle de `docente`.

## `experiecia` (ruta `/api/experiencias`)

| Columna | Tipo SQL | Reglas |
| ------- | -------- | ------ |
| `id` | `INT IDENTITY(1,1) NOT NULL` | PK. |
| `nombre_cargo` | `VARCHAR(45) NOT NULL` | Obligatorio. |
| `institucion` | `VARCHAR(45) NOT NULL` | Obligatoria. |
| `tipo` | `VARCHAR(45) NOT NULL` | Obligatorio. |
| `fecha_inicio` | `DATE NOT NULL` | Obligatoria. |
| `fecha_fin` | `DATE NULL` | Opcional; si existe, `>= fecha_inicio` (422). |
| `docente` | `INT NOT NULL` | FK a `docente(cedula)`; padre inexistente → 409. |
| `activo` | `BIT NOT NULL DEFAULT 1` | Borrado lógico. |

El nombre físico conserva la errata `experiecia` (D-v2-15). Detalle de
`docente`.

## `red_docente`

| Columna | Tipo SQL | Reglas |
| ------- | -------- | ------ |
| `red` | `INT NOT NULL` | PK/FK a `red(idr)`. |
| `docente` | `INT NOT NULL` | PK/FK a `docente(cedula)`. |
| `fecha_inicio` | `DATE NOT NULL` | Obligatoria. |
| `fecha_fin` | `DATE NULL` | Opcional; si existe, `>= fecha_inicio` (422). Antes era texto. |
| `act_destacadas` | `VARCHAR(MAX) NOT NULL` | Obligatorio. |
| `activo` | `BIT NOT NULL DEFAULT 1` | Borrado lógico. |

Tabla puente **con atributos**. PK compuesta (`red`, `docente`).
Repetir la pareja → 409.

## `estudio_ac`

| Columna | Tipo SQL | Reglas |
| ------- | -------- | ------ |
| `estudio` | `INT NOT NULL` | PK/FK a `estudios_realizados(id)`. |
| `area_conocimiento` | `VARCHAR(6) NOT NULL` | PK/FK a `area_conocimiento(id)`. |
| `activo` | `BIT NOT NULL DEFAULT 1` | Borrado lógico. |

Tabla puente **sin atributos editables**. No expone `PUT` ni `PATCH`.
Repetir la pareja → 409.

## `apoyo_profesoral`

| Columna | Tipo SQL | Reglas |
| ------- | -------- | ------ |
| `estudios` | `INT NOT NULL` | PK/FK a `estudios_realizados(id)`. |
| `con_apoyo` | `TINYINT NOT NULL` | Booleano (0/1); la API lo expone como `conApoyo: true/false`. |
| `institucion` | `VARCHAR(45) NOT NULL` | Obligatoria. |
| `tipo` | `VARCHAR(45) NOT NULL` | Obligatorio. |
| `activo` | `BIT NOT NULL DEFAULT 1` | Borrado lógico. |

Relación uno a uno con `estudios_realizados`. Una sola fila activa por
estudio; duplicado activo → 409; fila inactiva → se reactiva con `POST`
(C8). Detalle de `estudios_realizados`.

## `beca`

| Columna | Tipo SQL | Reglas |
| ------- | -------- | ------ |
| `estudios` | `INT NOT NULL` | PK/FK a `estudios_realizados(id)`. |
| `tipo` | `VARCHAR(45) NOT NULL` | Obligatorio. |
| `institucion` | `VARCHAR(80) NOT NULL` | Obligatoria. |
| `fecha_inicio` | `DATE NOT NULL` | Obligatoria. |
| `fecha_fin` | `DATE NULL` | Opcional; si existe, `>= fecha_inicio` (422). |
| `activo` | `BIT NOT NULL DEFAULT 1` | Borrado lógico. |

Relación uno a uno con `estudios_realizados`, con las mismas reglas de
`apoyo_profesoral`. Detalle de `estudios_realizados`.

## Frontera BD ↔ API (qué calcula la base y qué la API)

En la v2 la base asume más responsabilidad que en la v1:

| Responsabilidad | Dónde vive |
| --------------- | ---------- |
| Listar, consultar, crear, actualizar y retirar | Procedimientos almacenados (`sp_*`) |
| Filtrar activos en listados y consultas | Procedimientos (`WHERE activo = 1`) |
| Contar el total global de activos | `sp_listar_*` (primer result set) |
| Mantener `docente.total_estudios` | Disparador `trg_estudios_realizados_total` |
| Asignar `id` de `estudios_realizados`, `evaluacion_docente`, `reconocimiento` y `experiecia` | `IDENTITY` |
| Rechazar FKs inexistentes y parejas duplicadas | Motor (errores 547 / 2627 / 2601) |
| Rechazar un padre **retirado** al crear/modificar un hijo | API (`Service`), consultando `activo`; la FK sola no lo detecta → 409 |
| Reglas de fechas, campos obligatorios, `tipo`, `limite`, `PATCH` vacío | API (`Service`) |
| Regla "no retirar maestro con detalle activo" | Procedimiento (`sp_eliminar_*`, `THROW 50000`) + middleware → 409 |
| Reactivación de `apoyo_profesoral` y `beca` | API + procedimiento de actualización |
| Traducción de errores del motor a HTTP | API (helper + middleware) |

La base decide las reglas que puede comprobar con sus propios datos, con
`THROW 50000` y mensaje en castellano (por ejemplo, retirar un maestro con
detalle activo o repetir una pareja). Cuando la regla necesita contexto de
la petición (fechas, obligatorios, `limite`), vive en el servicio.

## Reglas de integridad referencial

- Toda FK apunta a una tabla existente y activa.
- Un hijo no se crea con un padre inexistente o retirado: 409.
- Una tabla puente no repite pareja: 409.
- Un maestro no se retira con detalle activo: 409 (regla del procedimiento, traducida por el middleware).
- El borrado es lógico en todas las tablas: `activo = 0`, nunca `DELETE`.
- `ON DELETE CASCADE` solo existe en `rol_usuario` (v3); no se usa en las
  tablas de la v2.
