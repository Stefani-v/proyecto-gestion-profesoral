<<<<<<< HEAD
# Constitución del proyecto

> **Documento permanente.** Estas reglas rigen TODAS las versiones del
> módulo Gestión Profesoral. Cada versión tiene además su propia
> especificación en `docs/spec_kit/`; ante conflicto, la constitución gana.

---

## Artículo 1 — El curso es POR VERSIONES y la especificación manda

- El sistema se construye por **versiones incrementales** (v1, v2, …), cada
  una con su spec kit propio (documentos 2 a 9). Una versión está TERMINADA
  solo cuando pasa sus criterios de aceptación; entonces se hace commit,
  **tag** (`v1`, `v2`, …) y solo después se escribe la spec siguiente.
- **No se anticipa** (**YAGNI**): nada de capas "por si acaso" ni tablas de
  más antes de la versión que las pida. El código de cada versión solo
  puede nombrar lo que su spec nombra.
- El repositorio siempre contiene la **versión en curso, funcionando**.

## Artículo 2 — Stack: C#, ASP.NET Core y React + Vite, con el SQL a la vista

- **Backend**: lenguaje **C#** sobre **ASP.NET Core** (**.NET 10**):
  controladores con atributos, inyección de dependencias del framework,
  `async/await` en todo el acceso a datos. Motor de datos: **SQL Server**.
- **SIN ORM de entidades** (sin Entity Framework): el SQL se escribe A
  MANO, visible y SIEMPRE parametrizado (`@parametro` — nunca concatenar
  valores). El ejecutor es **Dapper** (micro-ejecutor sobre ADO.NET):
  mapea fila→objeto pero JAMÁS genera SQL por nosotros.
- **Desde la v2, todo el CRUD pasa por procedimientos almacenados.** El SQL
  de listar, consultar, crear, actualizar y eliminar vive en el script de la
  base (`db/gestion_profesoral.sql`) con nombre versionado; el repositorio
  solo invoca el procedimiento con `CommandType.StoredProcedure` y parámetros
  `@parametro`. Escribir SQL de negocio dentro de un repositorio vuelve a
  estar prohibido a partir de la v2. La v1 queda refactorizada a este mismo
  esquema: no hay dos formas conviviendo.
- **Frontend**: **React + TypeScript** construido con **Vite** y estilado
  con **Tailwind CSS**, en **componentes separados**. Consume la API por
  HTTP y JAMÁS se conecta a la base de datos: si el frontend toca SQL
  Server, la arquitectura está rota.
- Paquetes externos permitidos en la v1 (y ninguno más sin que una spec
  lo pida): `Microsoft.Data.SqlClient` (el cliente oficial del motor),
  `Dapper` (el micro-ejecutor) y `Swashbuckle.AspNetCore` (Swagger).

## Artículo 3 — Arquitectura en capas con interfaces, desde el día 1

```
HTTP → Controller (valida el body contra la PETICIÓN del verbo → 422)
     → IServicioPrograma      (interfaz — reglas de negocio)
     → IRepositorioPrograma   (interfaz — el servicio no sabe qué motor hay)
     → RepositorioPrograma    (Dapper, invoca el procedimiento almacenado)
     → el procedimiento almacenado (SQL versionado en db/)
     → la base de datos
```

- El repositorio **no escribe SQL de negocio**: desde la v2 solo arma la
  llamada al procedimiento (`CommandType.StoredProcedure`) y le pasa los
  parámetros. El SQL se lee y se revisa en `db/gestion_profesoral.sql`, no
  repartido por el código de C#.
- Cuando una operación del negocio abarca varias filas (maestro + detalle o
  varios renglones de una tabla puente), el repositorio abre **una sola
  transacción** y ejecuta todos los procedimientos dentro de ella: o se
  guarda todo, o no se guarda nada.

- El controlador no toca SQL; el servicio no conoce HTTP ni el motor; el
  repositorio no conoce HTTP. Los contratos son `interface` de C#.
- **Solo el ensamblador** (la sección de registro de dependencias en
  `Program.cs`) conoce clases concretas. Todo lo demás recibe interfaces
  por constructor.
- El negocio comunica problemas con excepciones
  (`ValidacionExcepcion` → 422 · `NoEncontradoExcepcion` → 404 ·
  `ConflictoExcepcion` → 409 · `ArgumentException` → 400) y el controlador
  las traduce a HTTP.

**El frontend también tiene capas**, y aplica la misma regla de "una capa
solo habla con la de abajo":

```
Vista (src/pages/) → Cliente HTTP (src/services/) → fetch a la API
      └→ src/components/ (solo presentación: reciben props, no llaman a la API)
```

- Las **páginas** (`pages/`) obtienen sus datos a través del **cliente
  HTTP** (`services/`); `services/` es el único que conoce la URL de la API.
- Los **componentes** (`components/`) son presentación pura: nunca llaman
  `fetch` ni a `services/` — reciben los datos por props desde las páginas.
- **Nada del frontend conoce la cadena de conexión ni importa un driver de
  base de datos** (Artículo 2): toda la información llega vía HTTP desde la
  API.

## Artículo 4 — Borrado lógico, nunca borrado físico

- "Retirar" un registro es un **borrado lógico** (`activo = 0`), jamás un
  `DELETE` de la fila.
- Los listados solo devuelven activos; un registro retirado responde `404`
  desde afuera (GET/PUT/PATCH/DELETE) pero **sigue existiendo en la base de
  datos**, para que futuras versiones puedan consultarlo con un filtro
  explícito.

## Artículo 5 — Un solo comando

`docker compose up -d --build` deja TODO el sistema de la versión
funcionando, desde la primera versión, con tres contenedores: **SQL
Server**, **API** y **frontend**.

- La API va montada como volumen y corre con `dotnet watch`: guardar un
  `.cs` recompila y reinicia solo. El frontend corre en modo desarrollo con
  Vite.
- API y frontend viven en **un solo repositorio** (decisión del equipo),
  pero como **contenedores separados**: el frontend conserva su
  independencia y solo conoce a la API por HTTP.

## Artículo 6 — La base de datos viene DADA

La BD `gestion_profesoral` se crea desde `db/` con los scripts provistos
por el curso y se adecuan los tipos a la spec de la versión en curso — los
scripts se copian y ajustan, no se generan. El código de cada versión solo
puede nombrar las tablas que su spec le permite.

Desde la v2, `db/gestion_profesoral.sql` es también la **única casa del
SQL ejecutable**:

- los `ALTER TABLE` que corrigen el esquema (por ejemplo, el `IDENTITY` que
  le falta a `estudios_realizados.id`);
- los procedimientos almacenados de todo el CRUD de las 16 tablas del
  módulo (las 5 de la v1 incluidas);
- el disparador que mantiene `docente.total_estudios`.

El script se puede volver a correr: usa `DROP`/`CREATE OR ALTER` y deja la
base en el estado de la versión. Cuando un cambio de esquema no se puede
aplicar sobre la base existente (el caso del `IDENTITY` de la v2), el
quickstart exige recrear el volumen con `docker compose down -v`; eso se
documenta, no se improvisa.

## Artículo 7 — Todo en español, comentado para principiantes

- Nombres, rutas, mensajes, comentarios y documentación: **en español**.
- El código lleva **comentarios línea a línea**: qué significa cada
  construcción del lenguaje y para qué sirve aquí. El repositorio es
  material de estudio, no solo software.

## Artículo 8 — Contratos exactos

Los endpoints, formatos y códigos de estado de cada versión están en su
`6_contracts.md` y se cumplen **al pie de la letra** — incluido el
contraste didáctico PUT (reemplazo completo → 422 si falta un campo) vs
PATCH (parcial → 200 con el mismo body).

## Artículo 9 — Convenciones fijas

| Cosa                      | Convención                                                                                                                                                                                                                     |
| ------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Puertos del proyecto      | API **8036** · Frontend **8034** · SQL Server **21463** (puertos reservados de Gestión Profesoral; dentro de cada contenedor el servicio usa su puerto nativo: 8080/5173/1433)                                                    |
| Rutas                     | `/` (diagnóstico) · `/swagger` (documentación interactiva) · v1: `/api/areas-conocimiento` · `/api/terminos-clave` · `/api/lineas-investigacion` · `/api/programas` · `/api/redes` · v2: `/api/docentes` · `/api/estudios-realizados` · `/api/evaluaciones-docente` · `/api/reconocimientos` · `/api/experiencias` · `/api/vinculaciones-docente` · `/api/intereses-futuros` · `/api/redes-docente` · `/api/estudios-area` · `/api/apoyos-profesorales` · `/api/becas` · `/api/opciones/{recurso}` |
| Nombres                   | PascalCase en español; interfaces con prefijo `I`; en la API carpetas `Controllers/ Modelos/ Peticiones/ Servicios/ Repositorios/ Excepciones/`; en el frontend `src/components/ src/pages/ src/services/`                       |
| Sobre de respuesta        | Lecturas: `{total, limite, datos}` · Errores: `{error, mensaje}` (+ `detalles:[…]` en el 422)                                                                                                                                   |
| Errores                   | Body inválido (la petición) → **422** · `ValidacionExcepcion` → **422** · `ArgumentException` → **400** · `NoEncontradoExcepcion` → **404** · `ConflictoExcepcion` → **409** · `SqlException` con número **547** (FK), **2627/2601** (clave duplicada) o **50000** (`THROW` de negocio) → **409** · cualquier otra excepción o `SqlException` desconocida → **500** |
| Paginación                | Todos los listados aceptan `?limite=N`; **default 20**, `N` entero entre `1` y `100` (ver `2_spec.md` C6 de la v1) |
| Procedimientos            | `sp_<verbo>_<tabla>`: `sp_listar_`, `sp_consultar_`, `sp_crear_`, `sp_actualizar_`, `sp_eliminar_`; `CREATE OR ALTER`, `SET NOCOUNT ON`, parámetros `@`; devuelven la fila (o `{filas}` en eliminar) |
| Disparadores              | `trg_<tabla>_<evento>`; en SQL Server un solo disparador puede atender `INSERT, UPDATE, DELETE` y trabaja por conjuntos (`inserted`/`deleted`), nunca fila a fila |
| Credenciales (didácticas) | BD: `gestion_profesoral` · usuario `sa` · contraseña por **variable de entorno** (`MSSQL_SA_PASSWORD`, la que el contenedor de SQL Server `mssql` espera — la usa `db/init.sh`), nunca escrita en código ni versionada; `.env.example` en el repo, `.env` en el `.gitignore` |

---

## Enmienda v2 — 22/10/2026

La v2 no cambia de stack ni de capas: cambia **dónde vive el SQL** y agrega
las reglas que el curso exige para esta entrega.

| Artículo | Qué se enmienda                                                                                                                                 |
| -------- | ----------------------------------------------------------------------------------------------------------------------------------------------- |
| 2        | El SQL de negocio deja de estar en los repositorios y pasa a procedimientos almacenados. Dapper sigue siendo el ejecutor y sigue sin generar SQL. |
| 3        | El diagrama incluye el procedimiento entre el repositorio y la base. Las operaciones de varias filas se ejecutan en una sola transacción.        |
| 6        | El script de la base incorpora los `ALTER`, los procedimientos de las 16 tablas y el disparador de `docente.total_estudios`.                    |
| 9        | Se fijan los nombres `sp_<verbo>_<tabla>` y `trg_<tabla>_<evento>`, las rutas de la v2, el endpoint de opciones y el mapeo de errores de SQL Server a 409. |

**Razón:** el curso exige que el CRUD completo pase por procedimientos
almacenados y que exista al menos un disparador. La enmienda conserva el
principio didáctico de la v1 —SQL visible y parametrizado— pero lo traslada
al script de la base, que es donde la v2 debe poder revisarlo.

**Alcance:** la enmienda aplica desde la v2 en adelante. Los criterios de la
v1 siguen vigentes y se vuelven a correr completos (regresión).
=======
# Constitucion del Proyecto � Gestion Profesoral

## Articulo 1 � Stack Tecnologico
Backend en la tecnologia elegida por el equipo y frontend por HTTP.

## Articulo 2 � Capas y Separacion
Controlador -> Servicio -> Repositorio -> Base de Datos.

## Articulo 3 � SQL Parametrizado
Todas las consultas usan parametros.

## Articulo 4 � Secretos
Variables de entorno (.env) unicamente.

## Articulo 5 � Borrado Logico
Uso de columna activo (BIT, default 1).
>>>>>>> origin/rama-sofia
