# 8_tasks.md — v2: Gestión Profesoral

Regla: no se avanza de fase con la anterior en rojo. Un commit por fase
como mínimo. Verificar = correr la sección correspondiente de
`7_quickstart.md` y ver el código de estado esperado.

## Fase 0 — Inicio (ya cerrada)

- [x] Leer `VERSION_2.md`, el esquema y la v1.
- [x] Resolver el alcance, las tablas y las decisiones de la v2 →
      `2_spec.md`.
- [x] Confirmar con el equipo: stack, refactor de la v1, disparador A,
      409 de integridad, arreglos de esquema y recreación del volumen.

## Fase 1 — Elaboración (ya cerrada al escribir este documento)

- [x] `1_constitution.md` enmendado para la v2.
- [x] `0_mapa_versiones.md`.
- [x] `2_spec.md` con clarificaciones.
- [x] `3_plan.md` + chequeo de constitución (PASA).
- [x] `4_research.md`, `5_data_model.md`, `6_contracts.md`.
- [x] `7_quickstart.md`, `8_tasks.md` (este documento).
- [x] `GUIA_IA2.md` y `PROMPTS.md`.
- [ ] `9_checklist.md` firmado → Compuerta 3, **antes de programar**.

## Fase 2 — Construcción

### Fase A — el motor (primero la base, después los recursos)

1. **Arreglos de esquema**
   - Editar `db/gestion_profesoral.sql`:
     `estudios_realizados.id IDENTITY`, `red_docente.fecha_fin DATE NULL`,
     `docente.nacionalidad`, `docente_departamento.programa`,
     `docente.total_estudios`.
   - Ajustar `db/init.sh` por cortes: primero las 19 tablas y las 218
     áreas; después los 25 SPs de la v1; al final los 80 SPs y el
     disparador. Así `db-init` no queda en rojo entre pasos.
   - Verificar: `docker compose down -v && docker compose up -d --build`;
     `db-init` termina en verde.

2. **Procedimientos de la v1**
   - Escribir los 25 procedimientos de las 5 tablas de la v1 con el molde
     de `2_spec.md` C4.
   - Refactorizar los 5 repositorios de la v1 para que solo invoquen
     procedimientos (`CommandType.StoredProcedure`).
   - Verificar: bloque "Regresión de la v1" del quickstart completo.
     Este es el banco de pruebas del patrón; no se sigue si falla.

3. **Procedimientos de la v2**
   - Escribir los 55 procedimientos restantes (11 tablas × 5 verbos).
   - Incluir los dos result sets del listado, la fila en consultar/crear/
     actualizar y `{filas}` en eliminar.
   - Verificar: `SELECT COUNT(*) FROM sys.procedures ...` = 80.

4. **Disparador `total_estudios`**
   - `trg_estudios_realizados_total` por conjuntos, `AFTER INSERT, UPDATE,
     DELETE`.
   - Verificar: crear, editar y retirar estudios; `docente.total_estudios`
     cambia sin que la API lo envíe.

5. **Mapeo de errores de integridad**
   - `ErrorSqlHelper` + middleware: `547`, `2627`, `2601`, `50000` → 409;
     desconocido → 500.
   - Verificar: crear un hijo con padre inexistente devuelve 409, no 500.

### Fase B — los recursos

6. **Opciones de desplegables**
   - `/api/opciones/{recurso}` para los 7 recursos.
   - Verificar: devuelve `{clave, etiqueta}`, solo activos, 204 si vacío,
     404 si el recurso no existe.

7. **Docente (maestro)**
   - Controlador, servicio, repositorio, peticiones y modelo.
   - Mapear `TINYINT`/`BIT` (`insAcreditada`, `conApoyo`, `activo`) a
     `bool` en los modelos y a `0/1` en los parámetros.
   - Validaciones de C12 y 409 de cédula duplicada.
   - Verificar: `POST`, `GET`, `PUT`, `PATCH`, `DELETE` de docente; 409 con
     detalle activo; 404 después de retirar.

8. **Detalle de docente (4 colecciones)**
   - Endpoints anidados `GET/POST` para estudios, evaluaciones,
     experiencias y reconocimientos.
   - El `POST` recibe `{filas:[...]}` y ejecuta todo en una transacción.
   - Verificar: dos estudios en una petición → 201; una fila mala → 422 y
     no se guarda ninguna; `totalEstudios` correcto.

9. **Estudios realizados**
   - CRUD propio, `GET` con `apoyoProfesoral` y `beca`, validación de
     `tipo`, fechas y docente activo.
   - Verificar: CRUD completo, 409 con detalle activo, 422 por tipo o
     fecha inválidos.

10. **Evaluaciones, reconocimientos y experiencias**
    - CRUD propio de cada uno, con FK a docente y validaciones de fecha y
      calificación.
    - Verificar: CRUD completo y 409 con docente inexistente.

11. **Tablas puente con atributos**
    - `docente_departamento` y `red_docente`: CRUD con clave compuesta,
      `PUT`/`PATCH`, 409 de pareja repetida.
    - Verificar: asignar, repetir (409), editar, retirar.

12. **Tablas puente sin atributos**
    - `intereses_futuros` y `estudio_ac`: solo `GET`, `POST`, `DELETE`;
      `PUT`/`PATCH` → 405; pareja repetida → 409.
    - Verificar: asignar, repetir (409), retirar, `PUT` (405).

13. **Uno a uno: apoyo y beca**
    - CRUD con clave `estudios`, 409 si ya hay fila activa, reactivación de
      una fila inactiva, validación de fechas.
    - Verificar: crear, repetir (409), retirar, volver a crear (200 de
      reactivación).

14. **Frontend de docentes y detalle**
    - `VistaDocentes`, `FormularioDocente`, `DetalleDocente`,
      `SelectorRelacion`, servicio de opciones.
    - Verificar: desplegables con nombres, «(ninguna)» → null, detalle
      visible, varios renglones en un solo envío.

15. **Frontend de los demás recursos**
    - `VistaRecursoV2` para las tablas planas, `DetalleEstudio` para apoyo
      y beca, tablas puente sin botón de editar cuando no tienen atributos.
    - Verificar: CRUD desde la interfaz y errores en castellano.

16. **Colección de pruebas**
    - Agregar las peticiones nuevas, incluidas las que deben fallar (409,
      422, 404, 405).
    - Verificar: la colección corre completa contra la API.

### Transversales (aplican a toda la v2)

17. **409 nuevos de la v1**
    - `DELETE` de `programa`, `red`, `termino_clave`, `area_conocimiento`
      y `linea_investigacion` responde 409 cuando el maestro tiene
      asociaciones v2 activas (C5).
    - Los chequeos usan los repositorios hijos ya construidos; no hay SQL
      cruzado en los servicios de la v1.
    - Verificar: con asociación activa → 409 en castellano; sin asociación
      → 204, igual que antes.

18. **Regresión de la v1**
    - Correr el bloque completo del quickstart, no solo "debería funcionar".
    - Verificar: mismos códigos y cuerpos que en la v1, más los cinco 409
      nuevos de C5 (`programa`, `red`, `termino_clave`, `area_conocimiento`
      y `linea_investigacion`).

19. **Endurecer validación y errores**
    - Revisar que ningún mensaje exponga el motor, que ningún repositorio
      tenga SQL de negocio, que ningún listado se olvide de `activo = 1`.
    - Verificar: apagar la base un instante y confirmar 500 genérico; crear
      un hijo huérfano y confirmar 409 en castellano.

19. **Documentación de prompts**
    - Guardar en `PROMPTS.md` los prompts reales usados y las correcciones
      que se le hicieron a la IA.
    - Verificar: están las dos modalidades (chat e IDE agéntico) y las
      correcciones.

## Fase 3 — Transición

- [ ] `9_checklist.md` revisado y firmado por una persona.
- [ ] Quickstart completo corrido desde cero en máquina limpia
      (`docker compose down -v` y repetir todo).
- [ ] Colección de pruebas completa en verde.
- [ ] Merge a `main` vía PR, tag `v2`, enlaces entregados.
