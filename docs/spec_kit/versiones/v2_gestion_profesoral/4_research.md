# 4_research.md — v2: Gestión Profesoral

Decisiones numeradas, con su alternativa descartada y la razón. Nada de
esto se re-discute sin volver a este documento primero.

La numeración es **única por versión**: esta usa `D-v2-N`. Las decisiones
de la v1 (`D-v1-N`) siguen vigentes y están en
[`../v1_gestion_profesoral/4_research.md`](../v1_gestion_profesoral/4_research.md).

## D-v2-1 — Se conserva el stack C# / SQL Server, no se migra al PHP del ejemplo

**Alternativa descartada:** reescribir la API en PHP 8.3 + PDO + MariaDB y
el front en PHP, como describe `VERSION_2.md`.

**Razón:** el stack es una decisión del equipo y está fijado en el
Artículo 2 de la constitución. `VERSION_2.md` describe **el ejemplo del
curso**, que usa otro motor y otro lenguaje para enseñar los mismos
conceptos. Migrar a mitad de proyecto costaría la v1 entera y no aportaría
nada al módulo. Se adaptan las ideas (procedimientos, disparador, 409,
desplegables, maestro-detalle) al stack real.

## D-v2-2 — Todo el CRUD por procedimientos, incluida la v1

**Alternativa descartada:** dejar la v1 con SQL a mano y usar
procedimientos solo en las tablas nuevas.

**Razón:** el criterio 3 de `VERSION_2.md` habla de **todas las tablas**,
no solo de las nuevas. Tener dos estilos obliga a recordar cuál se usa en
cada repositorio y vuelve imposible revisar "no hay SQL escrito a mano" de
un vistazo. La refactorización de la v1 es parte de la v2 y se cierra con
la regresión.

## D-v2-3 — Convención de procedimientos y forma de devolver datos

**Alternativa descartada:** usar un procedimiento por verbo con
parámetros `OUT` para el total y el id, o un `sp_listar` que devuelva una
sola tabla con el total repetido en cada fila.

**Razón:** dos result sets (`total` y página) son la forma más simple de
conservar el sobre `{total, limite, datos}` sin duplicar datos ni inventar
parámetros de salida. Devolver la fila en crear/actualizar permite que la
API responda exactamente lo que quedó guardado, incluidos defaults y lo
calculado por el disparador. Devolver `{filas}` en eliminar permite
distinguir "retirado" de "ya no existía" (404) sin una consulta extra.
`CREATE OR ALTER` hace el script rerunnable.

## D-v2-4 — Un solo disparador por conjuntos para `total_estudios`

**Alternativa descartada:** tres disparadores separados (INSERT, UPDATE,
DELETE), o un cursor fila a fila.

**Razón:** SQL Server sí permite un disparador `AFTER INSERT, UPDATE,
DELETE`, y `inserted`/`deleted` ya traen todos los docentes afectados. Un
solo disparador por conjuntos recorre cada docente una vez, no una vez por
fila, y cubre el borrado lógico (que es un UPDATE) sin depender de que
alguien recuerde escribir los tres eventos. El cursor sería más lento y
más difícil de leer.

## D-v2-5 — Se elige la propuesta A (`docente.total_estudios`)

**Alternativa descartada:** sello de modificación (B), bitácora (C),
validación contra el maestro (D) o estado derivado (E).

**Razón:** A es la que mejor demuestra el disparador en este módulo: el
dato se calcula solo, se comprueba por la interfaz y su fallo se ve de
inmediato al retirar un estudio. B se podría confundir con un `DEFAULT`;
C agrega una tabla que no está en el alcance; D exige una regla de fechas
que el esquema no tiene; E inventa un estado que nadie pidió. A usa una
columna nueva mínima y un recálculo claro.

## D-v2-6 — Se corrigen los defectos de esquema en el script

Ver `2_spec.md` C3. Las alternativas eran:

- dejar `estudios_realizados.id` sin `IDENTITY` y asignarlo desde la API:
  descartada porque obliga a inventar un id y rompe la concurrencia;
- dejar `red_docente.fecha_fin` como texto: descartada porque no se puede
  validar ni comparar como fecha;
- convivir con `nacionalidaad` y `departamento`: descartadas porque son
  errores de nombre que confunden la API y la interfaz;
- calcular `total_estudios` en cada consulta: descartada porque el
  disparador es el requisito de la versión.

Corregir el esquema en el script es más barato que adaptar el código a
nombres equivocados para siempre.

## D-v2-7 — La base de la v2 se recrea con `down -v`

**Alternativa descartada:** un `ALTER TABLE` para convertir `id` en
`IDENTITY` sobre la base existente.

**Razón:** SQL Server no permite agregar `IDENTITY` a una columna
existente con un `ALTER TABLE` simple; habría que crear una tabla nueva,
copiar filas, renombrar y reconstruir FKs. En un proyecto de aula, con la
base de la v1 sin datos de producción, recrear el volumen es más simple y
más seguro. Se documenta en `7_quickstart.md` y se avisa antes de correrlo.

## D-v2-8 — Retirar un maestro con detalle activo responde 409

**Alternativa descartada:** permitir el retiro y dejar el detalle activo
apuntando a un maestro invisible, o retirar el detalle en cascada.

**Razón:** la base no impide el borrado lógico del padre. Dejarlo pasar
crea filas activas que ya no se pueden ver desde la pantalla del maestro
y que la interfaz no sabría cómo editar. La cascada lógica es una decisión
de negocio más agresiva que nadie pidió y podría retirar datos que el
usuario no quería tocar. El 409 obliga a decidir explícitamente: primero
se retira el detalle.

## D-v2-9 — Pareja repetida en tabla puente: siempre 409

**Alternativa descartada:** reactivar automáticamente una pareja retirada
al hacer `POST`.

**Razón:** una pareja es una asignación; repetirla cuando ya existe
—activa o retirada— es un conflicto de estado, no una creación. Reactivar
en silencio haría que un `POST` tuviera efectos distintos según el estado
previo y dificultaría la prueba del 409. Las tablas puente sin atributos
tampoco tienen sentido para `PUT`/`PATCH`: una pareja existe o no existe.

## D-v2-10 — `apoyo_profesoral` y `beca` sí reactivan una fila inactiva

**Alternativa descartada:** responder 409 si existe cualquier fila previa
para ese estudio, aunque esté inactiva.

**Razón:** a diferencia de una tabla puente, aquí la clave es un detalle
único del estudio, no una asignación entre dos maestros. Si el usuario
retiró el apoyo o la beca y luego quiere volver a registrarlo, obligarlo a
inventar otro estudio o a pedir soporte no tiene sentido. La reactivación
es explícita, actualiza los campos enviados y deja una sola fila activa.
Se documenta como excepción deliberada a D-v2-9.

## D-v2-11 — `PATCH` se resuelve con lectura + mezcla + actualización completa

**Alternativa descartada:** un `sp_actualizar_parcial_*` por tabla, con
`COALESCE` o SQL dinámico.

**Razón:** un procedimiento parcial por tabla duplicaría la lógica de
actualización y haría fácil olvidar una columna. Leer la fila actual,
mezclar solo los campos enviados y llamar al `sp_actualizar_*` completo
mantiene una sola sentencia de UPDATE por tabla, respeta el contraste
didáctico PUT/PATCH y no usa SQL dinámico. El costo es una lectura extra,
aceptable para este proyecto.

## D-v2-12 — El detalle en lote viaja en una sola petición y una transacción

**Alternativa descartada:** que el frontend haga una petición por cada
renglón.

**Razón:** `VERSION_2.md` lo exige explícitamente: tres renglones no son
cuatro peticiones; si la tercera falla no puede quedar medio registro. El
repositorio abre una transacción, ejecuta un procedimiento por fila y
confirma solo si todas pasaron. El contrato usa `{filas: [...]}` para no
confundir el lote con un objeto único.

## D-v2-13 — El número de `SqlException` decide el 409

**Alternativa descartada:** mirar solo `SqlException.Number == 50000` y
dejar los errores de FK y de clave duplicada como 500.

**Razón:** en SQL Server los tres casos llegan con números distintos:
`547` (FK), `2627`/`2601` (clave duplicada) y `50000` (`THROW` de negocio).
Si solo se mira el último, los casos más frecuentes —padre inexistente y
pareja repetida— se convierten en 500, que es exactamente lo que el
criterio 7 declara fallado. El helper traduce los cuatro números; lo
desconocido sigue siendo 500.

## D-v2-14 — Rutas con nombres de negocio, no nombres de tabla

**Alternativa descartada:** `/api/docente-departamento`,
`/api/evaluacion-docente` y `/api/experiecia` (nombre físico).

**Razón:** la ruta es parte de la interfaz pública y debe hablar el idioma
del usuario. `vinculaciones-docente` describe lo que la tabla significa;
`experiencias` corrige la ortografía sin tocar la tabla; `redes-docente` y
`estudios-area` se leen mejor que sus nombres físicos. El nombre de la
tabla solo aparece en el script y en el repositorio.

## D-v2-15 — Se conserva el nombre físico `experiecia`

**Alternativa descartada:** renombrar la tabla a `experiencia` en el
script de la v2.

**Razón:** el esquema proviene del curso y el nombre erróneo ya está en el
script, en las FKs y en la documentación. Renombrarlo obliga a tocar el
script base y cualquier material que lo cite, sin beneficio funcional. La
ruta y el modelo de C# sí usan la forma correcta; el nombre físico se
documenta como erratum heredado.

## D-v2-16 — Un endpoint de opciones por recurso

**Alternativa descartada:** que el frontend llame al listado completo de
cada recurso y arme las opciones en el navegador.

**Razón:** los listados están paginados y devuelven todos los campos; un
desplegable solo necesita `{clave, etiqueta}` de los activos. Un endpoint
dedicado evita traer datos de más, centraliza la etiqueta legible y
permite que el frontend cachee por recurso. También evita que el
desplegable dependa del orden o del límite del listado principal.

## D-v2-17 — `activo` ya existe: no se agrega otra vez

**Alternativa descartada:** seguir al pie de la letra el aviso de
`VERSION_2.md` y agregar `activo` con `ALTER` en la v2.

**Razón:** en este repositorio la v1 ya agregó `activo` a las 19 tablas;
el script actual lo demuestra. Un `ALTER` repetido fallaría. Se documenta
la diferencia y se usa la columna existente. La única columna nueva de la
v2 es `docente.total_estudios`.

## D-v2-18 — `total_estudios` es de solo lectura y cuenta solo activos

**Alternativa descartada:** aceptarlo en el body y dejar que el cliente lo
envíe, o contar también los estudios retirados.

**Razón:** si el cliente pudiera enviarlo, el disparador no estaría
demostrando nada y el dato se podría desincronizar. Contar solo
`activo = 1` es coherente con la regla de que lo retirado no se muestra ni
se cuenta en la interfaz.

## D-v2-19 — Reglas de validación explícitas

**Alternativa descartada:** dejar las validaciones "para cuando el cliente
las pida".

**Razón:** el material fuente no define todas las reglas, y una spec que no
las escribe las deja a la improvisación de quien programe. Se fijan:
fechas `YYYY-MM-DD`, `fecha_fin >= fecha_inicio`, `fecha_nacimiento <= hoy`,
`calificacion >= 0`, `tipo` de estudio entre los cuatro valores de
`programa`, textos obligatorios no vacíos y `limite` 1..100. Donde no hay
fuente (tope de calificación, unicidad de nombre de programa), se dice
explícitamente que queda fuera de alcance.

## D-v2-20 — La discrepancia de `VERSION_2.md` con la metodología no bloquea

**Alternativa descartada:** detener la spec hasta conseguir las secciones
faltantes de `0_METODOLOGIA.md`.

**Razón:** `VERSION_2.md` remite a secciones que no existen en el archivo
local, pero las reglas que afectan al código están en el propio
`VERSION_2.md` y en la constitución. Se anota la discrepancia para que el
equipo la conozca, y se sigue con las decisiones tomadas. Si el curso
publica la metodología completa, se contrasta antes de la entrega.

## D-v2-21 — `docente.cedula` es la clave natural

**Alternativa descartada:** agregar un `id` autoincremental y dejar la
cédula como columna única.

**Razón:** la cédula es el identificador que usa el negocio y el que ya
está en el esquema como PK. Agregar un id sintético obligaría a cambiar
todas las FKs y a que el usuario eligiera entre dos identificadores. El
duplicado de cédula se trata como 409, igual que los identificadores
naturales de la v1.

## D-v2-22 — El detalle también tiene rutas propias

**Alternativa descartada:** exponer el detalle solo a través del maestro.

**Razón:** el criterio 3 exige CRUD de las 11 tablas; cada tabla debe poder
listarse, consultarse, crearse, reemplazarse y retirarse por sí misma. Las
rutas anidadas (`/api/docentes/{cedula}/estudios-realizados`) existen para
la comodidad de la pantalla y el envío en lote, no para reemplazar las
rutas propias. Las dos formas usan los mismos procedimientos.

## D-v2-23 — El `POST` de docente no crea su detalle

**Alternativa descartada:** aceptar arrays de detalle dentro del `POST` de
`docente` y crear todo en una sola petición.

**Razón:** el requisito de "un solo envío" es para **varios renglones de
detalle**, no para el maestro y su detalle juntos. Un docente recién creado
todavía no tiene sus estudios, evaluaciones, experiencias ni
reconocimientos; la pantalla los agrega después con el endpoint de lote.
Esto mantiene el `POST` de docente simple y el contrato de detalle
explícito. La transacción se exige en el lote, que es donde importa.

## D-v2-24 — El listado devuelve dos result sets, no un conteo aparte

**Alternativa descartada:** un `sp_listar_*` que devuelva solo la página y
un `sp_contar_*` separado.

**Razón:** separar el conteo duplica la lógica de filtros y permite que
`total` y `datos` se calculen con criterios distintos si alguien cambia uno
y olvida el otro. Dos result sets en la misma llamada garantizan que el
total y la página salen de la misma consulta y del mismo filtro.
