# Reparto de trabajo — v2: Gestión Profesoral

Documento operativo del equipo. No reemplaza a `8_tasks.md` (que es la
fuente del qué): esto dice **quién** hace cada parte, con los roles que ya
venían de la v1.

| Persona | Rol | Área principal |
| ------- | --- | -------------- |
| **Sofía** | Frontend | Pantallas de la v2, desplegables y maestro-detalle |
| **Santiago** | Backend | Procedimientos, recursos de la v2 y refactor de la v1 |
| **Stefania** | Integradora (ambas) | Esquema, disparador, errores, compuerta y Fase 3 |

## Cómo se trabaja

- **Back y front en paralelo**, contra el contrato ya cerrado de
  `6_contracts.md`.
- **La única espera obligatoria es la Fase A**: hasta que la v1 no pase su
  regresión por procedimientos y el disparador no funcione, no se
  multiplica el patrón en las 11 tablas.
- Cada quien en su rama; todo por PR.
- Los prompts reales se anotan en `PROMPTS.md` a medida que se usan.

## Fase A — el motor

| # | Tarea | Responsable |
| - | ----- | ----------- |
| 1 | Arreglos de esquema en `db/gestion_profesoral.sql` y ajuste de `db/init.sh` | **Stefania** |
| 2 | Procedimientos de las 5 tablas de la v1 | **Santiago** |
| 3 | Refactor de los 5 repositorios de la v1 a procedimientos | **Santiago**, revisa **Stefania** |
| 4 | Regresión de la v1 | **Stefania** |
| 5 | Procedimientos de las 11 tablas de la v2 | **Santiago** |
| 6 | Disparador `trg_estudios_realizados_total` | **Stefania**, revisa **Santiago** |
| 7 | Helper/middleware de errores 547/2627/2601/50000 → 409 | **Stefania** |

## Fase B — los recursos

| # | Tarea | Responsable(s) |
| - | ----- | -------------- |
| 8 | Endpoint de opciones | **Santiago** (API) + **Sofía** (consumo) |
| 9 | Docente (maestro) | **Santiago** (API) + **Sofía** (vista) |
| 10 | Detalle de docente en lote (4 colecciones) | **Santiago** (API) + **Sofía** (vista) |
| 11 | Estudios realizados y sus uno a uno | **Santiago** (API) + **Sofía** (vista) |
| 12 | Evaluaciones, reconocimientos y experiencias | **Santiago** (API) + **Sofía** (vista) |
| 13 | Tablas puente con atributos | **Santiago** (API) + **Sofía** (vista) |
| 14 | Tablas puente sin atributos | **Santiago** (API) + **Sofía** (vista) |
| 15 | Frontend completo de la v2 (sin jerga, resiliente) | **Sofía**, con apoyo de **Stefania** |
| 16 | Colección de pruebas, incluidas las que deben fallar | **Santiago** + **Stefania** |

Los ítems 9-14 corren en paralelo API + vista una vez que la Fase A está
cerrada.

## Fase 3 — Transición

| Tarea | Responsable |
| ----- | ----------- |
| `9_checklist.md` revisado y firmado | **Stefania** |
| Quickstart completo desde cero (`docker compose down -v` y repetir) | **Stefania**, mirando a Sofía y Santiago |
| Revisión de `PROMPTS.md` (prompts reales y correcciones) | **Stefania** |
| Merge a `main` vía PR, tag `v2`, enlaces entregados | **Stefania** |

## Dónde verificar cada parte

Cada ítem se verifica corriendo el bloque correspondiente de
`7_quickstart.md`:

- Fase A: "Verificación del motor" y "Regresión de la v1".
- Docente: "Docente".
- Detalle: "Detalle en lote".
- Estudios: "Estudios realizados".
- Puentes: "Tabla puente con atributos" y "Tabla puente sin atributos".
- Uno a uno: "Uno a uno: apoyo y beca".
- Frontend: bloque "Frontend".
