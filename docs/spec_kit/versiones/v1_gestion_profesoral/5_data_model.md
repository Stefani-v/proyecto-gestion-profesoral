<<<<<<< HEAD
# 5_data_model.md — v1: Gestión Profesoral

Fuente: `modulo_gestion_profesoral.md` , `entrevista_gestion_profesoral.md`,
`historias_usuario_gestion_profesoral.md`.

## `area_conocimiento`

| Columna      | Tipo SQL                   | Reglas                                                                                              |
| ------------ | -------------------------- | --------------------------------------------------------------------------------------------------- |
| `id`         | `VARCHAR(6) PRIMARY KEY`   | identificador natural del catálogo (ej. `'1A01'`), lo asigna quien registra (C2)                     |
| `gran_area`  | `NVARCHAR(150) NOT NULL`   | obligatorio                                                                                         |
| `area`       | `NVARCHAR(150) NOT NULL`   | obligatorio                                                                                         |
| `disciplina` | `NVARCHAR(150) NOT NULL`   | obligatorio                                                                                         |
| `activo`     | `BIT NOT NULL DEFAULT 1`   | borrado lógico                                                                                      |

Datos del Excel: 218 registros (cargados en esta versión desde el script de
`db/`, ver D7). Los códigos (`'1A01'`, `'5C01'`, …) vienen así en el Excel
institucional; por eso `id` es `VARCHAR(6)` y no un autogenerado.

## `termino_clave`

| Columna          | Tipo SQL                    | Reglas                       |
| ---------------- | --------------------------- | ---------------------------- |
| `termino`        | `NVARCHAR(150) PRIMARY KEY` | identificador natural, único |
| `termino_ingles` | `NVARCHAR(150) NOT NULL`    | obligatorio                  |
| `activo`         | `BIT NOT NULL DEFAULT 1`    | borrado lógico               |

## `linea_investigacion`

| Columna       | Tipo SQL                   | Reglas         |
| ------------- | -------------------------- | -------------- |
| `id`          | `INT IDENTITY PRIMARY KEY` | autogenerado   |
| `nombre`      | `NVARCHAR(200) NOT NULL`   | obligatorio    |
| `descripcion` | `NVARCHAR(MAX) NOT NULL`   | obligatorio    |
| `activo`      | `BIT NOT NULL DEFAULT 1`   | borrado lógico |

## `programa`

| Columna        | Tipo SQL                   | Reglas                                                                      |
| -------------- | -------------------------- | --------------------------------------------------------------------------- |
| `id`           | `INT IDENTITY PRIMARY KEY` | autogenerado                                                                |
| `nombre`       | `NVARCHAR(200) NOT NULL`   | obligatorio                                                                 |
| `tipo`         | `NVARCHAR(20) NOT NULL`    | obligatorio; CHECK IN ('pregrado','especializacion','maestria','doctorado') |
| `nivel`        | `NVARCHAR(100) NOT NULL`   | obligatorio                                                                 |
| `fecha_inicio` | `DATE NOT NULL`            | obligatorio                                                                 |
| `fecha_cierre` | `DATE NULL`                | opcional; si existe, >= fecha_inicio                                        |
| `cohortes`     | `INT NOT NULL DEFAULT 0`   | entero >= 0                                                                 |
| `graduados`    | `INT NOT NULL DEFAULT 0`   | entero >= 0                                                                 |
| `ciudad`       | `NVARCHAR(100) NOT NULL`   | obligatorio                                                                 |
| `facultad`     | `NVARCHAR(150) NOT NULL`   | obligatorio                                                                 |
| `activo`       | `BIT NOT NULL DEFAULT 1`   | borrado lógico                                                              |

Datos del Excel: 191 registros (no cargados en esta versión, ver D7).

## `red`

| Columna  | Tipo SQL                   | Reglas                |
| -------- | -------------------------- | --------------------- |
| `idr`    | `INT IDENTITY PRIMARY KEY` | autogenerado          |
| `nombre` | `NVARCHAR(200) NOT NULL`   | obligatorio           |
| `url`    | `NVARCHAR(300) NULL`       | opcional (Historia 4) |
| `pais`   | `NVARCHAR(100) NOT NULL`   | obligatorio           |
| `activo` | `BIT NOT NULL DEFAULT 1`   | borrado lógico        |

## Frontera BD ↔ API (lo que la BD NO calcula)

Ninguna de estas 5 tablas tiene triggers, valores calculados por SP, ni
lógica en la base de datos más allá de `DEFAULT 1` en `activo` y el
`CHECK` de `tipo` en `programa`. Toda validación de negocio (fechas,
duplicados con mensaje amigable, límites de paginación) vive en la API.
La razón: la constitución (Artículo 3) concentra las reglas de negocio en
la capa de aplicación para que sean legibles y testeables desde C#, no
escondidas en la base de datos.
=======
# Modelo de Datos � v1
- TipoDocumento (id, codigo, nombre, activo)
- NivelAcademico (id, nombre, activo)
>>>>>>> origin/rama-sofia
