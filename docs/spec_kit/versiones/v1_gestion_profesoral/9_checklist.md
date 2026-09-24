# 9_checklist.md — v1: Gestión Profesoral

Cada casilla la marca **una persona del equipo** (no una IA), revisando la
parte que escribió otro integrante. Regla: no se escribe código con esta
lista en rojo.

## Requisitos medibles, únicos y verificables

- [ ] Cada uno de los 5 recursos (`areas-conocimiento`, `terminos-clave`,
      `lineas-investigacion`, `programas`, `redes`) tiene sus 6 endpoints
      (`GET` lista, `GET` por id, `POST`, `PUT`, `PATCH`, `DELETE`)
      documentados en `6_contracts.md` con su código de estado exacto.
- [ ] Ningún criterio de `historias_usuario_gestion_profesoral.md` quedó
      sin un endpoint o regla correspondiente en `6_contracts.md`.
- [ ] Ninguna sección de `2_spec.md` tiene `[NECESITA ACLARACIÓN]`
      pendiente.
- [ ] El chequeo de constitución en `3_plan.md` dice "PASA" y cada
      artículo tiene una fila explicando cómo se cumple.
- [ ] `5_data_model.md` incluye las 5 tablas con TODAS sus columnas del
      documento fuente (`modulo_gestion_profesoral.md` §2), sin campos
      inventados.
- [ ] Los criterios de aceptación de las 10 historias son verificables con
      un número o un código de estado (regla INVEST — Testable).

## Compuerta 1 — Clarificaciones

- [ ] La tensión "retirar programa / conservar graduados" está resuelta
      en `2_spec.md` C1 y coincide con lo que hace `ProgramaRepository`.
- [ ] Las 3 preguntas abiertas de la entrevista están explícitamente
      atendidas (resueltas o marcadas como fuera de alcance) en `2_spec.md`.

## Compuerta 2 — Constitución

- [ ] `3_plan.md` fue revisado artículo por artículo contra
      `1_constitution.md` y no hay ninguna fila en rojo.

## Antes de cerrar (Compuerta 3, esta misma)

- [ ] El quickstart (`7_quickstart.md`) se corrió de punta a punta en una
      máquina limpia y cada comando devolvió el código esperado.
- [ ] El frontend muestra los 5 catálogos y permite crear/editar cada uno.
- [ ] Con la API apagada, el frontend abre y avisa (no queda en blanco).
- [ ] No hay ningún secreto (cadena de conexión, contraseña) escrito en
      el código o en un archivo versionado; `.env` está en `.gitignore`;
      `.env.example` existe.
- [ ] Los 5 repositorios ejecutan SQL a mano con Dapper, siempre
      parametrizado (`@parametro`) — cero concatenación de strings con
      datos del cliente.
- [ ] `docker compose up -d --build` desde cero funciona con un solo
      comando.

## Firma

| Rol            | Nombre                   | Fecha                      |
| -------------- | ------------------------ | -------------------------- |
| Revisó y firma | **********\_\_********** | \_**\_/\_\_**/**\_\_\_\_** |

**Mientras esta lista tenga casillas sin marcar, la Fase 2 (Construcción)
no debería empezar.**
