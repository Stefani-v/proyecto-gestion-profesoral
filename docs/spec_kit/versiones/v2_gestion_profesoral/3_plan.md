# 3_plan.md — v2: Gestión Profesoral

## Stack confirmado

**Backend**

- C# · **.NET 10** · ASP.NET Core Web API.
- **Dapper** + **SQL Server 2022**.
- Arquitectura por capas:
  **Controller → Service → Repository → Dapper → procedimiento almacenado →
  SQL Server**.
- El SQL de negocio vive en `db/gestion_profesoral.sql`; el repositorio solo
  invoca procedimientos con `CommandType.StoredProcedure`.

**Frontend**

- **React + TypeScript**, construido con **Vite**.
- **Tailwind CSS** · componentes separados (`src/components/`, `src/pages/`,
  `src/services/`).
- Consumo de la API por HTTP · sin acceso directo a SQL Server.
- Formularios con desplegables de FK y vistas de maestro-detalle.

**Docker**

- Contenedor para la **API**.
- Contenedor para el **frontend**.
- Contenedor para **SQL Server**.
- Docker Compose para levantar todo (Artículo 5 de la constitución).

## Estructura de carpetas (un solo repositorio)

La estructura de la v1 se conserva. La v2 agrega recursos y piezas de
soporte; no inventa una arquitectura nueva.

```
proyecto-gestion-profesoral/
├── docs/spec_kit/
│   └── versiones/v2_gestion_profesoral/
├── db/
│   ├── gestion_profesoral.sql      tablas + ALTER + procedimientos + trigger
│   └── init.sh                     carga el script y verifica la v2
├── backend/
│   └── GestionProfesoral.Api/
│       ├── Controllers/
│       │   ├── (los 5 de la v1)
│       │   ├── DocentesController.cs
│       │   ├── EstudiosRealizadosController.cs
│       │   ├── EvaluacionesDocenteController.cs
│       │   ├── ReconocimientosController.cs
│       │   ├── ExperienciasController.cs
│       │   ├── VinculacionesDocenteController.cs
│       │   ├── InteresesFuturosController.cs
│       │   ├── RedesDocenteController.cs
│       │   ├── EstudiosAreaController.cs
│       │   ├── ApoyosProfesoralesController.cs
│       │   ├── BecasController.cs
│       │   └── OpcionesController.cs
│       ├── Modelos/
│       │   ├── (los de la v1)
│       │   ├── Docente.cs
│       │   ├── EstudioRealizado.cs
│       │   ├── EvaluacionDocente.cs
│       │   ├── Reconocimiento.cs
│       │   ├── Experiencia.cs
│       │   ├── VinculacionDocente.cs
│       │   ├── InteresFuturo.cs
│       │   ├── RedDocente.cs
│       │   ├── EstudioArea.cs
│       │   ├── ApoyoProfesoral.cs
│       │   ├── Beca.cs
│       │   └── Opcion.cs
│       ├── Peticiones/
│       │   ├── (las de la v1)
│       │   ├── CrearDocentePeticion.cs
│       │   ├── ReemplazarDocentePeticion.cs
│       │   ├── ActualizarDocenteParcialPeticion.cs
│       │   ├── (una terna equivalente por recurso de la v2)
│       │   └── CrearLotePeticion.cs      cuerpo { filas: [...] }
│       ├── Servicios/
│       │   ├── (interfaz + implementación por recurso de la v2)
│       │   ├── IServicioOpciones.cs
│       │   └── OpcionesServicio.cs
│       ├── Repositorios/
│       │   ├── (los de la v1, refactorizados a procedimientos)
│       │   ├── (interfaz + implementación por recurso de la v2)
│       │   ├── IRepositorioOpciones.cs
│       │   ├── OpcionesRepositorio.cs
│       │   └── SqlConnectionFactory.cs
│       ├── Excepciones/
│       │   ├── ValidacionExcepcion.cs
│       │   ├── NoEncontradoExcepcion.cs
│       │   ├── ConflictoExcepcion.cs
│       │   └── ErrorSqlHelper.cs         traduce SqlException → excepción de negocio
│       ├── Middleware/
│       │   └── ManejadorErroresMiddleware.cs
│       ├── Program.cs
│       ├── appsettings.json
│       └── GestionProfesoral.Api.csproj
│   └── Dockerfile
├── frontend/
│   ├── src/
│   │   ├── components/
│   │   │   ├── (los de la v1)
│   │   │   ├── recursos/SelectorRelacion.tsx
│   │   │   ├── docente/DetalleDocente.tsx
│   │   │   ├── docente/FormularioDocente.tsx
│   │   │   └── estudios/DetalleEstudio.tsx
│   │   ├── pages/
│   │   │   ├── (las de la v1)
│   │   │   ├── VistaDocentes.tsx
│   │   │   └── VistaRecursoV2.tsx
│   │   ├── services/
│   │   │   ├── api.ts
│   │   │   ├── recursos.ts
│   │   │   ├── opciones.ts
│   │   │   └── detalle.ts
│   │   ├── modelos/
│   │   │   ├── recurso.ts
│   │   │   ├── opcion.ts
│   │   │   └── docente.ts
│   │   └── config/
│   │       └── recursos.ts
│   ├── index.html
│   ├── vite.config.ts
│   ├── tailwind.config.js
│   ├── package.json
│   └── Dockerfile
├── docker-compose.yml
├── .env.example
└── .gitignore
```

## Diseño de capas aterrizado

### 1. Script de la base (`db/gestion_profesoral.sql`)

- Crea las 19 tablas (como hoy) con los **ALTER** de la v2 aplicados desde
  el `CREATE TABLE` o justo después:
  - `estudios_realizados.id INT IDENTITY(1,1)`;
  - `red_docente.fecha_fin DATE NULL`;
  - `docente.nacionalidad`;
  - `docente_departamento.programa`;
  - `docente.total_estudios INT NOT NULL DEFAULT 0`.
- Define **80 procedimientos**: 16 tablas × 5 verbos
  (`sp_listar_*`, `sp_consultar_*`, `sp_crear_*`, `sp_actualizar_*`,
  `sp_eliminar_*`). Todos con `CREATE OR ALTER`, `SET NOCOUNT ON` y
  parámetros `@`.
- Define el disparador `trg_estudios_realizados_total` sobre
  `estudios_realizados` (`AFTER INSERT, UPDATE, DELETE`), por conjuntos.
- Los procedimientos de listar devuelven dos result sets: `total` y la
  página. Los de consultar/crear/actualizar devuelven la fila. Los de
  eliminar devuelven `filas`.
- El script se puede volver a correr: `CREATE OR ALTER` y `DROP` de las
  tablas al inicio. Para el cambio de `IDENTITY` se exige recrear el
  volumen (`docker compose down -v`).

### 2. Repositorios

- Cada repositorio recibe `SqlConnectionFactory` por constructor.
- Un método por operación: `ObtenerTodosAsync`, `ContarActivosAsync`,
  `ObtenerPorIdAsync`, `CrearAsync`, `ReemplazarAsync`, `ActualizarAsync`,
  `RetirarAsync`.
- **No hay SQL de negocio en C#.** Cada método arma un
  `CommandDefinition` con `commandType: CommandType.StoredProcedure` y un
  objeto anónimo de parámetros.
- Los listados usan `QueryMultipleAsync` para leer `total` y `datos`.
- Las operaciones de detalle en lote abren una `SqlTransaction`, ejecutan
  el `sp_crear_*` por cada fila con `transaction:` y confirman al final.
- Los `TINYINT`/`BIT` (`ins_acreditada`, `con_apoyo`, `activo`) se leen
  como `bool` y se escriben como `0/1`; el contrato JSON siempre usa
  `true`/`false`.
- Si una llamada lanza `SqlException`, el repositorio la deja subir; el
  helper/middleware la traduce (punto 5).

### 3. Servicios

- Validan reglas de negocio antes de llamar al repositorio:
  - campos obligatorios y formatos de fecha;
  - `fecha_fin >= fecha_inicio`;
  - `fecha_nacimiento <= hoy`;
  - `calificacion >= 0`;
  - `tipo` de estudio permitido;
  - `limite` entre 1 y 100;
  - claves de URL contra el body en `PUT`;
  - `PATCH` vacío → 422.
- Comprueban **409 de negocio** antes de retirar un maestro con detalle
  activo (C5 de `2_spec.md`).
- Comprueban que todo padre exista **y esté activo** antes de crear o
  modificar un hijo; la FK del motor detecta la inexistencia, pero no un
  padre retirado. Si el padre no sirve → 409.
- Implementan `PATCH` como: leer fila actual → mezclar campos enviados →
  llamar al procedimiento de actualización completo. No hay SQL de PATCH.
- Para las tablas puente verifican la pareja y distinguen "no existe" de
  "duplicada".
- Para `apoyo_profesoral` y `beca` implementan la reactivación de una fila
  inactiva (C8).
- No envían nunca `activo` ni `total_estudios` al repositorio.

### 4. Controladores

- Rutas del Artículo 9 y de `2_spec.md` C16.
- `POST` → 201 con la fila creada.
- `POST` de colección anidada → 201 con las filas creadas.
- `GET` lista → 200 con `{total, limite, datos}`; si no hay activos → 204.
- `GET` por clave → 200 o 404.
- `PUT` → 200 con la fila reemplazada.
- `PATCH` → 200 con la fila actualizada.
- `DELETE` → 204; segunda vez → 404.
- Los bodies se validan contra las clases de `Peticiones/`; si el JSON no
  se puede leer o falta un campo obligatorio, el `ModelState` produce 422
  con `{error, detalles}` (mismo mecanismo de la v1).
- El controlador no conoce SQL ni el motor; solo llama al servicio.

### 5. Middleware y helper de errores

- `ErrorSqlHelper` (o un método equivalente) inspecciona
  `SqlException.Number`:
  - `547`, `2627`, `2601` → `ConflictoExcepcion` con mensaje en castellano;
  - `50000` → `ConflictoExcepcion` con el mensaje del `THROW`;
  - cualquier otro → se deja como error interno.
- `ManejadorErroresMiddleware` conserva los `catch` de la v1 y agrega el
  manejo de `SqlException` antes del `catch (Exception)` genérico.
- El mensaje del motor **nunca** se envía al cliente; solo se registra en
  el log.
- El 409 siempre usa `{error: "conflicto", mensaje: "..."}`.

### 6. Frontend

- **Configuración de recursos**: se amplía `DefinicionRecurso`/`Campo` con
  `tipo: "select"` y un `recursoOpciones` (por ejemplo, `docentes`,
  `programas`). El `value` es la clave y la etiqueta es el nombre.
- **Servicio de opciones**: `services/opciones.ts` llama a
  `GET /api/opciones/{recurso}` y cachea el resultado por recurso mientras
  dure la pantalla.
- **Formulario**: `SelectorRelacion.tsx` pinta el `<select>`, incluye
  «(ninguna)» cuando la FK es opcional y manda `null`, nunca cadena vacía.
- **Maestro-detalle**: `VistaDocentes.tsx` muestra el listado de docentes;
  al abrir uno, `DetalleDocente.tsx` muestra sus cuatro colecciones y
  permite agregar varios renglones en un solo envío.
- **Estudios**: `DetalleEstudio.tsx` muestra y edita `apoyo_profesoral` y
  `beca` del estudio abierto.
- **Tablas puente**: las que no tienen atributos muestran solo «asignar» y
  «retirar»; no muestran botón de editar.
- **Sin jerga**: la interfaz no muestra códigos HTTP, nombres de tablas ni
  siglas técnicas; los errores se muestran como mensajes en castellano.
- **Resiliencia**: si la API no responde, la pantalla abre y avisa (se
  conserva el comportamiento de la v1).

## Orden de construcción

1. **Fase A — motor**
   1. Arreglos de esquema en `db/gestion_profesoral.sql` y `down -v`.
   2. Procedimientos de las 5 tablas de la v1.
   3. Refactorización de los 5 repositorios de la v1.
   4. Regresión de la v1 por procedimientos.
   5. Procedimientos de las 11 tablas de la v2.
   6. Disparador de `total_estudios`.
   7. Middleware/helper de errores de SQL Server.

2. **Fase B — recursos**
   1. Opciones de desplegables.
   2. `docente` (maestro).
   3. Detalle de `docente` (4 colecciones) y endpoints anidados.
   4. `estudios_realizados` y sus uno a uno.
   5. Tablas puente con atributos y sin atributos.
   6. Frontend de docentes y detalle.
   7. Frontend de los demás recursos.
   8. Colección de pruebas y regresión final.

## Chequeo contra la constitución (Compuerta 2)

| Artículo | ¿Lo respeta el plan? | Cómo |
| -------- | -------------------- | ---- |
| 1 — Versiones | Sí | Solo entran las 11 tablas de la v2; nada de login, roles ni dashboard. |
| 2 — Stack | Sí | C# / .NET 10 / ASP.NET Core + Dapper + SQL Server; React + TS + Vite + Tailwind; sin ORM. |
| 2 — SQL en SP (enmienda v2) | Sí | Los 80 procedimientos viven en `db/`; los repositorios solo invocan. |
| 3 — Capas | Sí | Controller → Service → Repository → Dapper → SP; interfaces en todas las capas; transacción para el detalle. |
| 4 — Borrado lógico | Sí | `sp_eliminar_*` hace `UPDATE activo = 0`; listados filtran activos. |
| 5 — Un solo comando | Sí | `docker compose up -d --build` sigue levantando los tres contenedores. |
| 6 — BD dada | Sí | El script conserva las 19 tablas y agrega ALTER, SP y trigger versionados. |
| 7 — Español | Sí | Rutas, mensajes, comentarios y documentos en español. |
| 8 — Contratos exactos | Sí | `6_contracts.md` fija cuerpos, códigos y errores; se cumple al pie de la letra. |
| 9 — Convenciones | Sí | Rutas de la v2, `sp_*`/`trg_*`, `{total, limite, datos}`, 409 para integridad, `limite` 1..100. |

**Resultado del chequeo: PASA.** La enmienda v2 de la constitución cubre el
cambio de lugar del SQL; no hay conflicto con los artículos permanentes.
