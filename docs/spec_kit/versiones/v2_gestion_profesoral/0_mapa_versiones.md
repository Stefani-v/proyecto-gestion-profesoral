# Mapa de versiones — Módulo Gestión Profesoral

> La ruta completa del proyecto. Cada versión se especifica **solo cuando
> la anterior está cerrada** (commit + tag). Este mapa da la dirección; el
> spec kit de cada versión da el detalle.
>
> La ruta la define el alcance del módulo Gestión Profesoral; aquí no se
> inventa nada, se ordena. El mapa de la v1 se conserva en
> [`../v1_gestion_profesoral/0_mapa_versiones.md`](../v1_gestion_profesoral/0_mapa_versiones.md).

## Estado actual

| Versión | Qué entrega (acumulativo) | Estado |
| ------- | ------------------------- | ------ |
| v1 | CRUD de las 5 tablas sin clave foránea (`area_conocimiento`, `termino_clave`, `linea_investigacion`, `programa`, `red`), API + frontend. | **Cerrada** (tag `v1`) |
| **v2** | CRUD de las 11 tablas con clave foránea, **todo el CRUD de las 16 tablas por procedimientos almacenados**, un disparador, claves foráneas en desplegables, maestro-detalle en la interfaz y regresión de la v1. | **En curso** ([spec](2_spec.md)) |
| v3 | JWT, sesiones y control de acceso por roles; CRUD de `usuario`, `rol` y `rol_usuario` solo para administradores. | Sin especificar |
| v4 | 10 consultas multitabla, dashboard con gráficos, páginas corporativas con imagen propia, responsive/PWA y publicación. | Sin especificar |

## Qué tabla entra en qué versión

| Versión | Tablas |
| ------- | ------ |
| v1 | `area_conocimiento` · `termino_clave` · `linea_investigacion` · `programa` · `red` |
| **v2** | `docente` · `estudios_realizados` · `docente_departamento` · `intereses_futuros` · `evaluacion_docente` · `reconocimiento` · `experiecia` · `red_docente` · `estudio_ac` · `apoyo_profesoral` · `beca` |
| v3 | `rol` · `usuario` · `rol_usuario` |

Las 19 tablas **existen en la base desde la v1** (Artículo 6 de la
[constitución](../../1_constitution.md)). Lo que reparte esta tabla es qué
puede **nombrar el código** de cada versión, no qué existe en el motor.

## La regla grande de la v2: todo el CRUD por procedimientos

La v2 no se conforma con que las tablas nuevas usen procedimientos. Exige
que **las 16 tablas operables** (las 5 de la v1 + las 11 de la v2) tengan
sus cinco verbos en procedimientos almacenados:

- `sp_listar_<tabla>`
- `sp_consultar_<tabla>`
- `sp_crear_<tabla>`
- `sp_actualizar_<tabla>`
- `sp_eliminar_<tabla>` (borrado lógico: `UPDATE ... SET activo = 0`)

Los repositorios de la v1 se **refactorizan**: dejan de contener SQL y
pasan a invocar los procedimientos con Dapper. Al terminar la v2 no puede
quedar ni un repositorio con SQL de negocio escrito a mano. El SQL vive
completo en `db/gestion_profesoral.sql`.

## La v2 tiene dos fases: primero el motor, después los recursos

| Fase | Qué entrega | Su compuerta |
| ---- | ----------- | ------------ |
| **Fase A — el motor** | Arreglos de esquema, los procedimientos de las 16 tablas, el disparador de `docente.total_estudios`, el mapeo de errores de SQL Server a 409 y la refactorización de los 5 repositorios de la v1. | La **regresión de la v1** pasa completa, ahora por procedimientos. |
| **Fase B — los recursos** | Las 11 tablas de la v2, sus endpoints, sus desplegables de FK, el maestro-detalle en la interfaz y las tablas puente. | Los 12 criterios de aceptación de la v2, completos. |

**Por qué este orden.** Si se construyen primero las pantallas de la v2 y
después se refactoriza la v1, cualquier error del motor aparece con 11
recursos encima. Al revés, la v1 funciona como el banco de pruebas del
patrón de procedimientos antes de multiplicarlo.

## Relaciones maestro-detalle de este módulo

| Maestro | Detalle |
| ------- | ------- |
| `docente` | `estudios_realizados` · `evaluacion_docente` · `experiecia` · `reconocimiento` |
| `estudios_realizados` | `apoyo_profesoral` · `beca` |

Reglas de la v2 para esas relaciones:

1. Un detalle **no existe sin su maestro**: se crea desde el maestro o
   indicando su clave foránea; nunca se deja huérfano.
2. En la interfaz, al abrir un maestro se ve **su detalle ahí mismo**, y se
   pueden agregar varios renglones **en un solo envío**.
3. Varios renglones viajan en **una sola transacción**: si uno falla, no
   queda medio registro guardado.
4. Retirar un maestro con detalle activo responde **409** (decisión del
   equipo, ver `2_spec.md` C5); no se retira en cascada.

## Tablas puente de este módulo

| Tabla | Clave primaria | ¿Tiene atributos editables? |
| ----- | -------------- | --------------------------- |
| `docente_departamento` | (`docente`, `programa`) | Sí: `dedicacion`, `modalidad`, `fecha_ingreso`, `fecha_salida` |
| `intereses_futuros` | (`docente`, `termino_clave`) | No: solo la pareja y `activo` |
| `red_docente` | (`red`, `docente`) | Sí: `fecha_inicio`, `fecha_fin`, `act_destacadas` |
| `estudio_ac` | (`estudio`, `area_conocimiento`) | No: solo la pareja y `activo` |

Reglas:

- Repetir una pareja (activa o retirada) responde **409** siempre.
- Las tablas puente **sin atributos** no exponen `PUT` ni `PATCH`: una
  pareja existe o no existe, no se edita. Se asigna con `POST` y se retira
  con `DELETE` usando sus dos claves.
- Las tablas puente **con atributos** sí aceptan `PUT` y `PATCH`, siempre
  identificadas por su pareja de claves.

## Qué se entrega al cerrar la v2

- El spec kit completo de esta carpeta (documentos 0 y 2 a 9, guía de IA y
  prompts).
- `db/gestion_profesoral.sql` con los `ALTER`, los procedimientos y el
  disparador.
- El código de la API con repositorios que **solo llaman** procedimientos.
- Las pantallas de los recursos nuevos, con desplegables y maestro-detalle.
- La colección de pruebas con las peticiones nuevas, incluidas las que
  deben fallar (409, 422, 404).
- La regresión de la v1 corriendo completa.
- El tag `v2` sobre el commit que pasa los 12 criterios.

## Reglas del mapa

1. **No se anticipa nada de una versión futura** (Artículo 1): en la v2 no
   aparece login, token, rol ni dashboard.
2. **Una versión cerrada no se reabre**: los ajustes van en la siguiente,
   salvo la refactorización exigida por esta misma v2 (procedimientos).
3. **Regresión obligatoria**: al cerrar la v2, los criterios de la v1 deben
   seguir pasando, ahora a través de procedimientos.
4. El repositorio siempre muestra la **versión en curso, funcionando**.
5. **La estructura de la v2 no se toca** una vez aprobada. La v1 ya hizo su
   revisión de estructura; la v2 repite el patrón, no lo rediseña.
