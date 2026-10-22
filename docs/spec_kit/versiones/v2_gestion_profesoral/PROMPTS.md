# PROMPTS.md — v2: Gestión Profesoral

Bitácora de los prompts que **de verdad** se usaron para generar el código
de la v2, por chat y con IDE agéntico, y de **lo que hubo que corregirle a
la IA**.

> Este documento se completa durante la Fase 2. Los prompts de abajo son
> los prompts de arranque recomendados y quedan como plantilla; cada
> entrada debe registrar el prompt real, el resultado y la corrección. No
> se entregan solo los prompts que funcionaron: las correcciones son la
> parte más valiosa.

## Formato de cada entrada

```text
### [fecha] — [tarea de 8_tasks.md]

Modalidad: chat | IDE agéntico
Documentos leídos: ...
Prompt:
  ...
Resultado: ...
Qué salió mal: ...
Corrección (prompt): ...
Verificación: comando / código de estado / captura
```

---

## Prompts de arranque

### 1. Refactor de la v1 a procedimientos (chat)

```text
Contexto: proyecto Gestión Profesoral, v2. Lee
docs/spec_kit/versiones/v2_gestion_profesoral/2_spec.md (C2, C4, C19),
6_contracts.md (convenciones y §1 a §5) y
backend/GestionProfesoral.Api/Repositorios/ProgramaRepositorio.cs.
Tarea: escribe los procedimientos sp_listar_programa, sp_consultar_programa,
sp_crear_programa, sp_actualizar_programa y sp_eliminar_programa en
db/gestion_profesoral.sql, y refactoriza ProgramaRepositorio para que solo
los invoque con CommandType.StoredProcedure.
Restricciones:
- Listar devuelve dos result sets: total y página.
- Consultar/crear/actualizar devuelven la fila.
- Eliminar hace UPDATE activo = 0 y devuelve filas.
- Nada de SQL en C#.
Verificación: corre el bloque "Regresión de la v1" de 7_quickstart.md.
```

### 2. Procedimientos de una tabla de la v2 (chat)

```text
Contexto: v2, tabla docente. Lee 5_data_model.md (docente),
6_contracts.md §2 y 2_spec.md C4, C10, C11, C12, C17.
Tarea: escribe los cinco procedimientos de docente en
db/gestion_profesoral.sql.
Restricciones:
- Nombres sp_listar_docente, etc.; CREATE OR ALTER; SET NOCOUNT ON.
- Listar filtra activo = 1 y devuelve total + página.
- No incluyas total_estudios en INSERT/UPDATE: lo calcula el disparador.
- Devuelve la fila como quedó guardada.
Verificación: SELECT COUNT(*) FROM sys.procedures ... y el bloque "Docente"
del quickstart.
```

### 3. Disparador de total_estudios (IDE agéntico)

```text
Lee 2_spec.md C10 y 3_plan.md §1. Implementa en
db/gestion_profesoral.sql el disparador trg_estudios_realizados_total
sobre estudios_realizados, AFTER INSERT, UPDATE, DELETE, por conjuntos con
inserted y deleted. Debe recalcular docente.total_estudios contando solo
estudios activos y cubrir el cambio de docente (recalcular el viejo y el
nuevo). No uses cursores. Muéstrame el SQL y explícame por qué el caso
UPDATE es el que cubre el borrado lógico.
```

### 4. Middleware de errores de integridad (IDE agéntico)

```text
Lee 2_spec.md C11 y 3_plan.md §5. Amplía
ManejadorErroresMiddleware/crea ErrorSqlHelper para que SqlException con
Number 547, 2627 o 2601 responda 409, y Number 50000 responda 409 con el
mensaje del THROW. Cualquier otro número debe seguir siendo 500 sin
exponer el mensaje del motor. No cambies los catch existentes de la v1.
Verificación: POST de un estudio con docente inexistente debe dar 409.
```

### 5. Recurso docente completo (chat)

```text
Contexto: v2. Lee 6_contracts.md §2, 5_data_model.md (docente) y
2_spec.md C12, C13, C14, C17.
Tarea: implementa DocenteController, DocenteServicio, DocenteRepositorio,
las peticiones de crear/reemplazar/parcial y el modelo, siguiendo el patrón
de la v1.
Restricciones:
- El repositorio solo invoca los sp_* con CommandType.StoredProcedure.
- Valida fechaNacimiento <= hoy; fechaActualizacion default hoy en POST y
  obligatoria en PUT.
- No aceptes totalEstudios ni activo.
- 409 para cédula duplicada y para línea de investigación inexistente.
- PUT y PATCH sobre retirado dan 404.
Verificación: bloque "Docente" del quickstart.
```

### 6. Detalle en lote (chat)

```text
Contexto: v2. Lee 2_spec.md C4, C6 y 6_contracts.md §3.
Tarea: implementa POST /api/docentes/{cedula}/estudios-realizados (y los
otros tres endpoints anidados) recibiendo {filas:[...]}.
Restricciones:
- Una sola transacción; si una fila falla, ROLLBACK y no se guarda nada.
- El docente sale de la URL, no del body.
- Devuelve 201 con {datos:[...]}.
- 422 si el lote está vacío o una fila es inválida; 409 si el docente no
  existe/está retirado.
Verificación: dos estudios en una petición y luego GET del docente con
totalEstudios = 2.
```

### 7. Frontend de docente (chat)

```text
Contexto: v2. Lee 6_contracts.md §2 y §3, 2_spec.md C9 y C19.
Tarea: crea VistaDocentes, FormularioDocente y DetalleDocente.
Restricciones:
- La línea de investigación se elige de un desplegable cargado desde
  /api/opciones/lineas-investigacion; muestra nombre y manda id; incluye
  «(ninguna)» que manda null.
- Al abrir un docente se ve su detalle y se pueden agregar varios estudios
  en un solo envío.
- No muestres PUT, PATCH, 422, FK ni nombres de tablas.
- Si la API no responde, la pantalla abre y avisa.
Verificación: bloque "Frontend" del quickstart.
```

### 8. Tablas puente (IDE agéntico)

```text
Contexto: v2. Lee 2_spec.md C7 y 6_contracts.md §8 a §11.
Tarea: implementa docente_departamento, intereses_futuros, red_docente y
estudio_ac.
Restricciones:
- Las tablas puente con atributos tienen PUT/PATCH; las que no tienen
  atributos no los exponen (405).
- Repetir una pareja da 409, esté activa o retirada.
- El DELETE usa las dos claves en la URL.
- No reactives parejas retiradas.
Verificación: asignar, repetir (409), retirar y PUT en una tabla sin
atributos (405).
```

---

## Bitácora real (se completa durante la Fase 2)

### [fecha] — [tarea]

Modalidad:
Documentos leídos:
Prompt:

```text
...
```

Resultado:
Qué salió mal:
Corrección (prompt):

```text
...
```

Verificación:

---

### [fecha] — [tarea]

Modalidad:
Documentos leídos:
Prompt:

```text
...
```

Resultado:
Qué salió mal:
Corrección (prompt):

```text
...
```

Verificación:
