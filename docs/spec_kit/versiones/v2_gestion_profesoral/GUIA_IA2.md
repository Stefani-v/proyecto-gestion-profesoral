# Guía de IA — v2: Gestión Profesoral

Esta guía explica **cómo usar el spec kit para generar código con IA** sin
perder las decisiones del equipo. No es un documento de requisitos: los
requisitos están en `2_spec.md` y `6_contracts.md`. Esto es el **cómo**.

> Regla de oro: la IA implementa lo que el spec dice. Si el spec no lo
> dice, no se inventa: se pregunta al equipo y se escribe primero en el
> spec.

## 1. Qué leer antes de pedir código

En este orden:

1. `docs/spec_kit/1_constitution.md` (incluida la enmienda v2).
2. `0_mapa_versiones.md` de esta carpeta.
3. `2_spec.md` (alcance y clarificaciones).
4. `5_data_model.md` (tablas y reglas).
5. `6_contracts.md` (endpoints exactos).
6. `3_plan.md` y `4_research.md` (estructura y por qué).
7. `8_tasks.md` (orden de construcción).

No se pide "hazme el CRUD de la v2". Se pide **una tarea de `8_tasks.md`**
con los documentos que le corresponden.

## 2. Reglas que la IA no puede romper

Estas son las que más se olvidan y las que más caro salen:

| Regla | Qué significa en la práctica |
| ----- | ---------------------------- |
| SQL solo en procedimientos | El repositorio no contiene `SELECT`, `INSERT`, `UPDATE` ni `DELETE`. Solo `CommandType.StoredProcedure` y parámetros `@`. |
| Nada de SQL concatenado | Ni en C#, ni en el script. Todo parámetro va con `@nombre`. |
| Nada de ORM | No Entity Framework, no Dapper.Contrib, no generadores de SQL. |
| Nombres exactos | `sp_<verbo>_<tabla>`, `trg_<tabla>_<evento>`, rutas y campos de `6_contracts.md`. |
| `activo` no se edita | No aparece en bodies de entrada. Se maneja con `DELETE`. |
| `total_estudios` no se envía | Lo calcula el disparador; la API no lo manda. |
| Errores 409 | `547`, `2627`, `2601`, `50000` → 409. Lo desconocido → 500. |
| Transacciones | El detalle en lote se guarda completo o no se guarda. |
| Sin jerga en la UI | La pantalla no dice «PUT», «PATCH», «422», «FK» ni nombres de tablas. |
| Español | Nombres, mensajes, comentarios y documentación. |

## 3. Cómo pedir una tarea (plantilla)

Un buen prompt tiene cinco partes:

1. **Contexto**: qué versión, qué tabla/recurso y qué documentos leer.
2. **Tarea**: una sola tarea de `8_tasks.md`.
3. **Restricciones**: las reglas de la tabla de arriba que apliquen.
4. **Contrato**: el fragmento exacto de `6_contracts.md`.
5. **Verificación**: qué comando o código de estado debe pasar.

Ejemplo:

```text
Contexto: proyecto Gestión Profesoral, v2. Lee
docs/spec_kit/versiones/v2_gestion_profesoral/2_spec.md (C4, C9, C12),
5_data_model.md (docente) y 6_contracts.md §2.
Tarea: implementa el recurso docente (maestro) en la API, siguiendo el
patrón de capas de la v1: Controller → Service → Repository con interfaces.
Restricciones:
- El repositorio solo invoca sp_listar_docente, sp_consultar_docente,
  sp_crear_docente, sp_actualizar_docente y sp_eliminar_docente con
  CommandType.StoredProcedure; no escribas SQL en C#.
- No aceptes totalEstudios ni activo en los bodies.
- Valida fechaNacimiento <= hoy y fechaActualizacion (default hoy en POST).
- Mapea 547/2627/2601/50000 a 409 en el middleware/helper.
- Devuelve los códigos de 6_contracts.md §2.
Verificación: corre el bloque "Docente" de 7_quickstart.md y muestra los
códigos obtenidos.
```

## 4. Orden recomendado para usar la IA

No se le pide todo a la vez. Se avanza por tareas verificables:

1. **Esquema y procedimientos de la v1** → regresión de la v1.
2. **Procedimientos de la v2** → conteo de 80 en `sys.procedures`.
3. **Disparador** → `total_estudios` cambia solo.
4. **Helper/middleware de errores** → hijo huérfano da 409.
5. **Opciones** → desplegables con `{clave, etiqueta}`.
6. **Docente** → CRUD y validaciones.
7. **Detalle en lote** → transacción y `{filas}`.
8. **Estudios, evaluaciones, reconocimientos, experiencias** → CRUD.
9. **Tablas puente** → 409 y 405.
10. **Uno a uno** → 409 y reactivación.
11. **Frontend** → desplegables, maestro-detalle, sin jerga.
12. **Regresión y pruebas** → todo verde.

## 5. Qué revisar cuando la IA entrega

No se acepta "compila" como verificación. Se revisa:

- [ ] ¿El repositorio tiene SQL? Si sí, se devuelve.
- [ ] ¿Los nombres de procedimientos y rutas coinciden con el spec?
- [ ] ¿Los códigos de estado son los del contrato?
- [ ] ¿Los listados filtran `activo = 1` y devuelven `{total, limite, datos}`?
- [ ] ¿El detalle en lote usa una transacción?
- [ ] ¿Los errores de integridad dan 409 y no 500?
- [ ] ¿La UI muestra nombres en los desplegables y manda claves?
- [ ] ¿La UI evita jerga técnica?
- [ ] ¿Se agregaron pruebas para los casos que deben fallar?

## 6. Errores típicos de la IA en esta versión

| Error | Cómo se detecta | Corrección |
| ----- | --------------- | ---------- |
| Escribe SQL en el repositorio "para simplificar" | `grep` de `SELECT`/`INSERT`/`UPDATE`/`DELETE` en `Repositorios/` | Reemplazar por la llamada al `sp_*` |
| Concatena parámetros | Buscar `+` o interpolación dentro de strings SQL | Parámetros `@` y `CommandType.StoredProcedure` |
| Devuelve la lista sin el sobre | El frontend no encuentra `datos` | `{total, limite, datos}` |
| Olvida `WHERE activo = 1` | Un retirado sigue apareciendo | Agregar el filtro en el procedimiento |
| Hace un `POST` por cada renglón | Varias peticiones en la pestaña Red | Endpoint de lote con `{filas}` y transacción |
| Manda `total_estudios` desde la API | El disparador no se demuestra | Quitarlo del body y del repositorio |
| Mapea todo `SqlException` a 500 | El hijo huérfano da 500 | Traducir 547/2627/2601/50000 a 409 |
| Reactiva parejas de tablas puente | Repetir una pareja da 201 | 409 siempre en tablas puente |
| Pone botón de editar en una tabla puente sin atributos | La UI permite editar una pareja | Solo asignar/retirar |
| Muestra «Error 422» en la pantalla | La UI habla en jerga | Mensaje en castellano |
| Cambia el esquema sin decirlo | El script no coincide con `5_data_model.md` | Volver al spec y actualizarlo primero |

## 7. Cómo registrar los prompts

Cada vez que se use IA se anota en `PROMPTS.md`:

- la modalidad (chat o IDE agéntico);
- el prompt exacto;
- qué salió mal;
- qué se corrigió y con qué prompt;
- el resultado verificable.

Lo más valioso para la sustentación **no es el prompt que funcionó**, sino
la corrección que arregló lo que la IA hizo mal. Eso demuestra que el
equipo dirigió el trabajo.

## 8. Límites

- La IA no decide reglas de negocio nuevas. Si falta una regla, se escribe
  en `2_spec.md` y se consulta al equipo.
- La IA no cambia la constitución ni el mapa de versiones.
- La IA no toca la v1 para "mejorarla" fuera de la refactorización a
  procedimientos.
- La IA no inventa tablas, columnas ni endpoints que el spec no nombre.
- La IA no reemplaza la verificación humana: el quickstart y el checklist
  los corre una persona.
