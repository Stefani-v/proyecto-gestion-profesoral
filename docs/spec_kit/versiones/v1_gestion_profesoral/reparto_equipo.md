# Reparto de trabajo — v1: Gestión Profesoral

Documento operativo del equipo. No reemplaza a `8_tasks.md` (que sigue sin
nombres y es la fuente del qué): esto dice **quién** hace cada parte. Roles:

| Persona      | Rol                 | Área principal                     |
| ------------ | ------------------- | ---------------------------------- |
| **Sofía**    | Frontend            | Historia 10 (las 5 vistas)         |
| **Santiago** | Backend             | Historias 1 a 9 (la API)           |
| **Stefania** | Integradora (ambas) | Infraestructura, compuerta, Fase 3 |

## Cómo se trabaja (resumen)

- **Front y back en paralelo desde el día 1.** Sofía construye contra el
  JSON de `6_contracts.md` (ya cerrado), sin esperar al backend. Se prueba
  contra la API cuando esté arriba.
- **La única espera obligatoria es la compuerta del paso 0** (revisión de
  estructura con `programa` construido). Hasta que Stefania escriba la
  decisión en `4_research.md`, nadie repite el patrón en las otras tablas.
- Cada quien en su rama; TODO por PR (0_METODOLOGIA §Git).

## Fase 2 — Construcción

| #   | Tarea                                                                                                                                                       | Responsable(s)                         |
| --- | ----------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------- |
| 1   | **Infraestructura base**: `docker-compose.yml`, Dockerfile de la API, `.env.example`, `.gitignore` — que `docker compose up -d --build` levante sin errores | **Stefania**                           |
| 2   | **Paso 0 — `programa`**: API (controller/service/repo/peticiones, Historias 1-3)                                                                            | **Santiago** (API)                     |
|     | Ídem — su vista del front (listado + formulario + errores 422)                                                                                              | **Sofía** (vista)                      |
| 3   | **Compuerta**: revisión de estructura (back/front/contrato) y decisión escrita en `4_research.md` — conduce y da el visto bueno                             | **Stefania**                           |
| 4   | **Historia 5 — áreas de conocimiento** (id natural `VARCHAR(6)`, duplicados → 409)                                                                          | **Santiago** (API) + **Sofía** (vista) |
| 5   | **Historia 6 — términos clave** (duplicados y retirados → 409)                                                                                              | **Santiago** (API) + **Sofía** (vista) |
| 6   | **Historia 7 — líneas de investigación** (PATCH parcial)                                                                                                    | **Santiago** (API) + **Sofía** (vista) |
| 7   | **Historia 4 — redes** (url opcional)                                                                                                                       | **Santiago** (API) + **Sofía** (vista) |
| 8   | **Historia 8 — paginación** en los 5 controllers (total global, limite 1..100)                                                                              | **Santiago**, revisa **Stefania**      |
| 9   | **Historia 9 — errores/SQL**: middleware, SQL parametrizado en los 5 repositorios                                                                           | **Santiago**, revisa **Stefania**      |
| 10  | **Historia 10 — frontend de las 5 vistas** completo                                                                                                         | **Sofía**, con apoyo de **Stefania**   |

Nota: los ítems 4-7 corren **en paralelo** API + vista por recurso, una
vez aprobado el patrón en la compuerta.

## Fase 3 — Transición

| Tarea                                                                                      | Responsable                            |
| ------------------------------------------------------------------------------------------ | -------------------------------------- |
| `9_checklist.md` revisado y firmado                                                        | **Stefania**                           |
| Quickstart completo desde cero en máquina limpia (`docker compose down -v` y repetir todo) | **Stefania**, mirando Sofía y Santiago |
| Merge a `main` vía PR, tag `v1`, enlaces entregados                                        | **Stefania**                           |

## Dónde verificar cada parte

Cada ítem se verifica corriendo el bloque correspondiente de
`7_quickstart.md` y viendo el código de estado esperado. Los bloques por
historia: "Historia 1/2/3", "Historia 5", "Historia 6", "Historia 7",
"Historia 4", "Historia 8" y el bloque "Frontend" para las 5 vistas.
