# Guía de IA — v1: Gestión Profesoral

Esta guía explica **cómo el equipo usa la IA para construir la v1 sin perder
las decisiones tomadas en el spec kit**. No es un documento de requisitos:
los requisitos están en `2_spec.md` y `6_contracts.md`. Esto es el **cómo**
y, sobre todo, el **qué se le permite y qué no se le permite** a la IA.

> **Regla de oro:** la IA implementa lo que la spec dice. Si la spec no lo
> dice, no se inventa: se pregunta al equipo, se decide y se escribe primero
> en `2_spec.md` o en `4_research.md`.

## 1. Principio de trabajo: el equipo dirige, la IA ejecuta

La IA se usa como **acelerador de implementación**, no como fuente de
decisiones. El equipo lee las fuentes, escribe el spec kit, decide las
reglas y después delega en la IA tareas pequeñas y verificables. Ningún
resultado de la IA se acepta sin revisión humana.

| Rol | Quién | Qué hace |
| --- | ----- | -------- |
| **Dirección** | Todo el equipo | Lee el spec, decide reglas, aprueba cambios y sustenta el código. |
| **Ejecución asistida** | La IA | Escribe código, SQL y pruebas **dentro** de lo que el spec ya fijó. |
| **Revisión** | Un integrante distinto de quien pidió el código | Verifica contra `6_contracts.md` y corre el quickstart. |
| **Integración** | El encargado del `main` | Revisa el PR, hace el merge y pone el tag. Nunca la IA. |

Cuatro compromisos que hacen verificable el uso de la IA:

1. **Spec antes de prompt.** No se pide código de algo que no está escrito.
2. **Una tarea por prompt.** Nada de «hazme todo el CRUD».
3. **Resultado verificable.** Cada tarea termina en un comando o un código
   de estado del `7_quickstart.md`, no en «se ve bien».
4. **Comprensión humana.** Todo código generado debe poder explicarse en la
   sustentación individual; si el equipo no lo entiende, no se integra.

## 2. Qué leer antes de pedir código

En este orden:

1. `docs/spec_kit/1_constitution.md`.
2. `0_mapa_versiones.md` (de esta versión y el general).
3. `2_spec.md` (alcance, clarificaciones C1–C6 y criterios de aceptación).
4. `5_data_model.md` (tablas, tipos y reglas de cada columna).
5. `6_contracts.md` (endpoints, cuerpos y códigos exactos).
6. `3_plan.md` y `4_research.md` (estructura y por qué de cada decisión).
7. `8_tasks.md` (orden de construcción y compuertas).

No se pide «hazme el CRUD de la v1». Se pide **una tarea de `8_tasks.md`**
con los documentos y el contrato que le corresponden.

## 3. Prompt maestro: cómo se le habla a la IA

Antes de la primera tarea de una sesión se pega este prompt. Fija el rol, el
método y los límites; a partir de ahí solo se pide la tarea concreta.

```text
Actúa como implementador del proyecto Gestión Profesoral, versión 1.

Cómo trabajamos:
- La especificación manda. Antes de escribir código lee los documentos que
  te indique el equipo; no supongas requisitos que no estén escritos.
- Implementa UNA tarea a la vez y detente. No adelantes trabajo de la v2:
  en la v1 no hay claves foráneas, ni docente, ni login, ni dashboard.
- Si la spec es ambigua o falta una regla, no la inventes: señálala y
  espera la decisión del equipo.
- Respeta el stack y las capas: Controller → Service → Repository → Dapper
  → SQL Server. El frontend solo habla HTTP con la API.
- Escribe SQL parametrizado con @parametro, visible en el repositorio.
  No uses ORM ni generadores de SQL. No concatenes valores del cliente.
- Usa los nombres de rutas, campos y códigos de 6_contracts.md al pie de
  la letra.
- Todo en español: nombres, mensajes, comentarios y documentación.
- Los secretos se leen de variables de entorno; nunca los escribas en el
  código ni en archivos versionados.
- Cada entrega debe poder verificarse con un bloque de 7_quickstart.md.
  Dime qué comando correr y qué código de estado demuestra que quedó bien.

Al terminar, resume en tres líneas: qué implementaste, qué documentos
seguiste y cómo se verifica. No modifiques archivos fuera de la tarea.
```

Ese prompt no reemplaza la lectura del spec: la ordena. La IA no decide
reglas de negocio, no cambia la constitución y no cierra versiones.

## 4. Reglas que la IA no puede romper en la v1

Son las que más se olvidan y las que más caro salen en la revisión:

| Regla | Qué significa en la práctica |
| ----- | ---------------------------- |
| SQL solo en el repositorio | El SQL vive en `Repositorios/`, escrito a mano y visible. Ni en el controller ni en el service. |
| Nada de SQL concatenado | Todo valor del cliente viaja como `@parametro` con Dapper; nunca interpolado en el string. |
| Nada de ORM | No Entity Framework, no Dapper.Contrib, no generadores de SQL. |
| Capas respetadas | El controller no conoce SQL; el service concentra las reglas; el repositorio solo persiste. |
| Nombres exactos | Rutas, campos y códigos de `6_contracts.md`; no se renombran «para que suene mejor». |
| `activo` no se edita | No aparece en los cuerpos de entrada; se maneja solo con `DELETE` (borrado lógico). |
| Borrado lógico | `DELETE` hace `UPDATE activo = 0`; el listado filtra activos y el retirado responde `404`. |
| Duplicados | Identificador natural repetido —activo o retirado— responde `409`, nunca `500`. |
| Paginación | `?limite=N` entre 1 y 100, default 20; respuesta `{total, limite, datos}` con `total` global. |
| Listado vacío | Responde `204 No Content`, no `200` con arreglo vacío. |
| Sin jerga en la UI | La pantalla no dice «PUT», «PATCH», «422» ni nombres de tablas. |
| Español | Rutas, mensajes, comentarios y documentación en español. |
| Sin secretos | Cadena de conexión y credenciales por variables de entorno; `.env` fuera de git. |
| No anticipar la v2 | Ni FK, ni `docente`, ni procedimientos almacenados: eso es la siguiente versión. |

## 5. Cómo pedir una tarea (plantilla)

Un buen prompt tiene cinco partes:

1. **Contexto**: versión, recurso y documentos exactos que debe leer.
2. **Tarea**: una sola tarea de `8_tasks.md`.
3. **Restricciones**: las reglas de la tabla anterior que apliquen.
4. **Contrato**: el fragmento exacto de `6_contracts.md`.
5. **Verificación**: el bloque del quickstart o el código de estado que
   debe pasar.

Ejemplo, para la rebanada de `programa`:

```text
Contexto: proyecto Gestión Profesoral, v1. Lee 2_spec.md (C1, C5, C6),
5_data_model.md (programa), 6_contracts.md §4 y 3_plan.md (capas).
Tarea: implementa el recurso programa completo (POST, GET lista, GET por
id, PUT, PATCH, DELETE) con Controller → Service → Repository, siguiendo
el patrón de 3_plan.md.
Restricciones:
- El repositorio usa Dapper y SQL parametrizado con @; no escribas ORM ni
  concatenes valores.
- Valida fecha_inicio y fecha_cierre en formato YYYY-MM-DD; fecha_cierre
  >= fecha_inicio; tipo en pregrado|especializacion|maestria|doctorado;
  cohortes y graduados enteros >= 0.
- En POST cohortes y graduados valen 0 si no se envían; en PUT son
  obligatorios.
- No aceptes activo en los cuerpos.
- Devuelve 201/200/204/404/409/422 según 6_contracts.md §4.
Verificación: corre el bloque "Historia 1/2/3" del quickstart y muestra los
códigos obtenidos.
```

## 6. Orden recomendado para usar la IA

Se avanza por tareas verificables y se respeta la compuerta del paso 0
(`8_tasks.md` y `0_mapa_versiones.md`):

1. **Infraestructura base** → `docker compose up -d --build` levanta.
2. **Rebanada de `programa`** (historias 1, 2 y 3) → quickstart de programa.
3. **Compuerta de estructura** → decisión escrita en `4_research.md`
   **antes** de tocar la segunda tabla.
4. **Las otras cuatro tablas** (áreas, términos, líneas, redes) → una por
   prompt, cada una con su verificación.
5. **Paginación transversal** → bloque de la Historia 8.
6. **Validación y manejo de errores** → forzar un error de BD y confirmar
   el `500` genérico sin exponer el motor.
7. **Frontend de las cinco vistas** → listados, formularios, errores por
   campo y aviso cuando la API no responde.
8. **Regresión y quickstart completo desde cero** → todo en verde.

La compuerta del punto 3 es obligatoria: si la estructura se cambia, se
actualizan la constitución y `3_plan.md` **antes** de repetir el patrón.
La IA no toma esa decisión.

## 7. Qué revisar cuando la IA entrega

«Compila» no es verificación. Se revisa contra el spec:

- [ ] ¿El SQL está en el repositorio, parametrizado y sin concatenar?
- [ ] ¿Los nombres de rutas, campos y códigos coinciden con `6_contracts.md`?
- [ ] ¿El listado filtra activos y devuelve `{total, limite, datos}` con
      `total` global?
- [ ] ¿El listado vacío responde `204` y el retirado `404`?
- [ ] ¿El duplicado responde `409` (también si el registro está retirado)?
- [ ] ¿`PUT` exige el reemplazo completo y `PATCH` acepta subconjuntos?
- [ ] ¿El service concentra las reglas y el repositorio quedó delgado?
- [ ] ¿El frontend consume solo la API y no muestra jerga técnica?
- [ ] ¿Se respetaron los secretos por variables de entorno?
- [ ] ¿Se agregó o corrió la verificación del quickstart para el cambio?
- [ ] ¿El código se entiende lo suficiente para sustentarlo sin la IA?

Si una respuesta es «no», se devuelve la tarea con el prompt de corrección;
no se parcha a mano sin dejar rastro.

## 8. Errores típicos de la IA en esta versión

| Error | Cómo se detecta | Corrección |
| ----- | --------------- | ---------- |
| Concatena valores en el SQL | Buscar `+` o interpolación dentro de strings SQL | Parámetros `@` con Dapper |
| Mete SQL en el service o el controller | `SELECT`/`INSERT`/`UPDATE`/`DELETE` fuera de `Repositorios/` | Mover al repositorio |
| Renombra rutas o campos «para mejorar» | Comparar con `6_contracts.md` | Volver al contrato |
| Devuelve la lista sin el sobre | El frontend no encuentra `datos` | `{total, limite, datos}` |
| Olvida filtrar `activo = 1` | Un retirado sigue apareciendo | Agregar el filtro al listado |
| Devuelve `200` con arreglo vacío | Listado sin datos | `204 No Content` |
| Edita `activo` desde POST/PUT/PATCH | Aparece en el cuerpo de entrada | Quitarlo; solo `DELETE` |
| Mapea la PK duplicada a `500` | Crear con un id retirado da `500` | Detectar el conflicto y responder `409` |
| Deja `PATCH`/`PUT` sobre inactivo en `200` | Editar un retirado funciona | Responder `404` |
| Pone `total` de la página | El cliente cree que no hay más datos | `total` global, `datos` paginados |
| Muestra «Error 422» en pantalla | La UI habla en jerga | Mensaje en castellano |
| Anticipa FK o `docente` | Aparecen tablas de la v2 en la v1 | Revertir: eso es la v2 |
| Cambia el esquema sin decirlo | El script no coincide con `5_data_model.md` | Volver al spec y actualizarlo primero |

## 9. Cómo se registra el uso de la IA

El uso de IA se documenta para que sea **auditable**, no para exhibirlo. Por
cada sesión se anota:

```text
### [fecha] — [tarea de 8_tasks.md]

Modalidad: chat | IDE agéntico
Documentos leídos: ...
Prompt:
  ...
Resultado: ...
Qué salió mal: ...
Corrección (prompt):
  ...
Verificación: comando / código de estado / captura
```

El registro vive junto al spec kit de la versión y se apoya en el historial
de git: cada tarea termina en un commit descriptivo, y las decisiones que la
IA no podía tomar quedan en `4_research.md` (por ejemplo, la compuerta del
paso 0 y las decisiones `D-v1-*`).

Lo más valioso para la sustentación **no es el prompt que funcionó**, sino
la corrección que arregló lo que la IA hizo mal. Eso demuestra que el equipo
dirigió el trabajo y entendió el resultado.

## 10. Límites

- La IA **no decide reglas de negocio**: si falta una, se escribe en
  `2_spec.md` y la aprueba el equipo.
- La IA **no cambia** la constitución, el mapa de versiones ni los
  contratos por su cuenta.
- La IA **no anticipa** la v2 ni toca la v1 cerrada para «mejorarla».
- La IA **no inventa** tablas, columnas, endpoints ni códigos de estado que
  el spec no nombre.
- La IA **no reemplaza** la verificación humana: el quickstart y el
  checklist los corre una persona.
- La IA **no firma** commits, merges ni tags: eso es del equipo y del
  encargado del `main`.
- La IA **no se usa para ocultar** trabajo no entendido: en la sustentación
  cada estudiante responde por su rama y por su código.
