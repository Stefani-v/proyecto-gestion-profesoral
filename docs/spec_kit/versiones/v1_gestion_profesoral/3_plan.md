<<<<<<< HEAD
# 3_plan.md — v1: Gestión Profesoral

## Stack confirmado

**Backend**

- C# · **.NET 10** · ASP.NET Core Web API.
- **Dapper** (SQL a mano, visible y parametrizado) + **SQL Server**.
- Arquitectura por capas: **Controller → Service → Repository → Dapper → SQL Server**.

**Frontend**

- **React + TypeScript**, construido con **Vite**.
- **Tailwind CSS** · Componentes separados (`src/components/`, `src/pages/`,
  `src/services/`).
- Consumo de la API mediante HTTP · **sin acceso directo a SQL Server**.

**Docker**

- Contenedor para la **API**.
- Contenedor para el **frontend**.
- Contenedor para **SQL Server**.
- **Docker Compose** para levantar todo (Artículo 5 de la constitución).

## Estructura de carpetas (un solo repositorio)

`API` y `frontend` viven en este repositorio, como dos árboles separados
que Docker Compose construye por separado (decisión del equipo, ver
`1_constitution.md` Artículo 5).

```
proyecto-gestion-profesoral/
├── docs/spec_kit/
├── db/
│   └── gestion_profesoral.sql          crea las 5 tablas de la v1 + catálogo
├── backend/
│   └── GestionProfesoral.Api/
│       ├── Controllers/
│       │   ├── AreasConocimientoController.cs
│       │   ├── TerminosClaveController.cs
│       │   ├── LineasInvestigacionController.cs
│       │   ├── ProgramasController.cs
│       │   └── RedesController.cs
│       ├── Modelos/
│       │   ├── AreaConocimiento.cs
│       │   ├── TerminoClave.cs
│       │   ├── LineaInvestigacion.cs
│       │   ├── Programa.cs
│       │   ├── Red.cs
│       │   ├── ErrorResponse.cs
│       │   └── PagedResult.cs
│       ├── Peticiones/                 body de cada verbo (una clase por operación)
│       ├── Servicios/
│       │   ├── IServicioAreaConocimiento.cs      …y una interfaz + impl por recurso
│       │   ├── AreaConocimientoServicio.cs
│       │   └── …
│       ├── Repositorios/
│       │   ├── IRepositorioAreaConocimiento.cs   …una interfaz + impl por recurso
│       │   ├── AreaConocimientoRepositorio.cs    (Dapper, SQL a mano)
│       │   ├── …
│       │   └── SqlConnectionFactory.cs
│       ├── Excepciones/
│       │   ├── ValidacionExcepcion.cs
│       │   ├── NoEncontradoExcepcion.cs
│       │   └── ConflictoExcepcion.cs
│       ├── Middleware/
│       │   └── ManejadorErroresMiddleware.cs
│       ├── Program.cs                 registro de dependencias (el único que
│       │                              conoce clases concretas)
│       ├── appsettings.json
│       └── GestionProfesoral.Api.csproj
│   └── Dockerfile
├── frontend/
│   ├── src/
│   │   ├── main.tsx
│   │   ├── App.tsx
│   │   ├── components/                presentación reutilizable
│   │   ├── pages/                     una vista por catálogo
│   │   └── services/                  cliente HTTP de la API
│   ├── index.html
│   ├── vite.config.ts
│   ├── tailwind.config.js             estilos: solo vía configuración de Tailwind
│   ├── package.json
│   └── Dockerfile
├── docker-compose.yml                 sqlserver + api + frontend
├── .env.example
└── .gitignore
```

## Diseño de capas aterrizado

- **Repository:** un método por operación (`ObtenerTodosAsync`,
  `ObtenerPorIdAsync`, `CrearAsync`, `ReemplazarAsync`,
  `ActualizarParcialAsync`, `RetirarAsync`). Cada uno abre su propia
  `SqlConnection` vía `SqlConnectionFactory` y ejecuta el SQL a mano con
  **Dapper** (`.QueryAsync<T>`, `.ExecuteAsync`) usando `@parametro` — sin
  ORM que genere consultas.
- **Service:** valida las reglas de negocio de la v1 (fechas de `programa`
  y límites enteros, duplicados → `ConflictoExcepcion`, `limite` de
  paginación) y delega la persistencia al Repository. El controlador no
  conoce el motor; el repositorio no conoce a `Service` ni al HTTP.
- **Controller:** valida el body contra la petición del verbo (PUT completo
  → 422 si falta un campo; PATCH parcial); traduce las excepciones de
  negocio a HTTP vía el middleware de errores.
- **Middleware de errores:** atrapa cualquier excepción no controlada
  (incluida `SqlException`), la registra en el log del servidor, y responde
  un error genérico 500 sin exponer el mensaje del motor — cumple el
  Artículo 9 y el criterio 4 de la Historia 9.
- **CORS:** la API habilita el origen del frontend (`http://localhost:8034`)
  para que el navegador permita el consumo por HTTP.

## Chequeo contra la constitución (Compuerta 2)

| Artículo                  | ¿Lo respeta el plan?    | Cómo                                                                                                                                                                                             |
| ------------------------- | ----------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| 1 — Versiones             | Sí                      | La v1 entrega solo lo que su spec pide; nada de v2 (tablas con FK) se construye todavía                                                                                                          |
| 2 — Stack                 | Sí                      | C# / .NET 10 / ASP.NET Core + Dapper + SQL Server; frontend React + TS + Vite + Tailwind sin tocar la BD; packages solo los 3 del artículo                                                  |
| 3 — Capas                 | Sí                      | Back: Controller → Service → Repository con interfaces; Service desde la v1 con las reglas de negocio reales. Front: pages → services (HTTP) → components; `services/` es el único que conoce la URL de la API          |
| 4 — Borrado lógico        | Sí                      | Columna `activo` en las 5 tablas; `RetirarAsync` hace UPDATE, no DELETE                                                                                                                          |
| 5 — Un solo comando       | Sí                      | `docker compose up -d --build` levanta sqlserver + api + frontend desde la raíz                                                                                                                  |
| 6 — BD dada               | Sí                      | `db/gestion_profesoral.sql` copiado del curso y ajustado a la spec de la v1                                                                                                                      |
| 7 — Español               | Sí                      | Rutas, mensajes y comentarios en español en API y frontend                                                                                                                                       |
| 8 — Contratos exactos     | Sí                      | `6_contracts.md` se cumple al pie de la letra, incluido PUT vs PATCH                                                                                                                              |
| 9 — Convenciones          | Sí                      | Puertos 8036/8034/21463; sobres `{total, limite, datos}` y `{error, mensaje, detalles}`; errores según la tabla del artículo 9; `limite` default 20                                              |

**Resultado del chequeo: PASA.** No se necesita enmendar la constitución
ni corregir el plan.
=======
# Plan de Arquitectura � v1
Estructura en capas: Controllers, Services, Repositories y Models.
>>>>>>> origin/rama-sofia
