# Mapa de versiones — Módulo Gestión Profesoral

> La ruta completa del proyecto. Cada versión se especifica **solo cuando
> la anterior está cerrada** (commit + tag). Este mapa da la dirección; el
> spec kit de cada versión da el detalle.
>
> La ruta la define el alcance del módulo Gestión Profesoral
> (`modulo_gestion_profesoral.md`, del curso); aquí no se inventa nada, se
> ordena.

## La estrategia: back y front EN PARALELO

**Cada versión entrega su parte de la API _y_ su parte del front**, y una
versión **no está cerrada** si la API responde y la pantalla no.

- La **API** es C# sobre **ASP.NET Core** (**.NET 10**) con **Dapper** +
  **SQL Server**, por capas `Controller → Service → Repository → Dapper →
  SQL Server`, expuesta en el puerto **8036**.
- El front es **React con TypeScript** sobre **Vite**, con **Tailwind CSS**,
  en un tercer contenedor, en el puerto **8034**. Habla con la API solo por
  HTTP: no tiene cadena de conexión, ni driver de base de datos, ni servicio
  `sqlserver` en su `depends_on`.
- Se organiza en `src/components/ | src/pages/ | src/services/`, con **un
  módulo por recurso**: cada versión abre las carpetas de sus recursos y no
  toca las de las anteriores.
- API y frontend viven en **un solo repositorio**, pero como **contenedores
  separados**.

Está exigido por los artículos 2 (stack) y 5 (un solo comando) de la
[constitución](../../1_constitution.md).

## La ruta

| Versión | Qué agrega (acumulativo)                                                                                                                                                                                | Estado                                       |
| ------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------- |
| **v1**  | CRUD completo de las **5 tablas sin clave foránea** (`area_conocimiento`, `termino_clave`, `linea_investigacion`, `programa`, `red`), con el catálogo de `area_conocimiento` sembrado. En **dos pasos**: una tabla, revisión de estructura, y las otras cuatro | **En curso** ([spec](2_spec.md))             |
| v2      | CRUD de las **11 tablas con clave foránea** (`docente` y las que la referencian): las FK como listas desplegables cargadas desde la API, y validación de integridad referencial                          | Sin especificar                              |
| v3      | **JWT**, sesiones y control de acceso por roles; CRUD de `usuario`, `rol` y `rol_usuario` solo para administradores                                                                                     | Sin especificar                              |
| v4      | **10 consultas multitabla** (4+ tablas cada una), dashboard con gráficos, páginas corporativas con imagen propia, responsive/PWA y **publicación**                                                       | Sin especificar                              |

## Qué tabla entra en qué versión

Las 19 tablas de la base, repartidas:

| Versión | Tablas                                                                                                                                                                                       |
| ------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **v1**  | `area_conocimiento` · `termino_clave` · `linea_investigacion` · `programa` · `red`                                                                                                            |
| v2      | `docente` · `estudios_realizados` · `docente_departamento` · `intereses_futuros` · `evaluacion_docente` · `reconocimiento` · `experiecia` · `red_docente` · `estudio_ac` · `apoyo_profesoral` · `beca` |
| v3      | `rol` · `usuario` · `rol_usuario`                                                                                                                                                            |

> **Ojo:** las 19 tablas **existen en la base desde la v1** (Artículo 6 de
> la [constitución](../../1_constitution.md) — `db/gestion_profesoral.sql` las
> crea completas, copiadas del curso). Lo que reparte esta tabla es qué
> puede **nombrar el código** de cada versión, no qué existe en el motor.

## La v1 tiene DOS PASOS: primero una tabla, después las cuatro

La v1 entrega las cinco tablas, pero **no las cinco al mismo tiempo**.

| Paso                       | Qué entrega                                                                                                                                                       | Su compuerta                                                                                  |
| -------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------- |
| **Paso 0 — la rebanada**   | **Una** tabla completa de punta a punta: controlador, servicio, repositorio, interfaces, peticiones, y su vista del front (listado + formulario + errores 422)    | **Una decisión escrita** sobre la estructura: se conserva, o se cambia — y se cambia **aquí** |
| **Paso 1 — la repetición** | Las **cuatro** restantes, con el patrón ya aprobado                                                                                                               | Los criterios de aceptación de la v1, completos                                               |

**El paso 0 no es la entrega: es el prototipo del patrón.** Su producto más
importante no es el CRUD que funciona, sino la respuesta a una pregunta:
**¿esta estructura aguanta cinco recursos?**

### La compuerta del paso 0 es una revisión de estructura

Antes de repetir nada, se para y se revisa lo que la rebanada mostró.
Preguntas concretas, no impresiones:

| Dónde        | Qué se pregunta                                                                                                                                                                                                                           |
| ------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| **Back**     | ¿Las tres capas se sostuvieron, o alguna quedó vacía de contenido —un servicio que solo reenvía al repositorio—? ¿`Peticiones/` necesitó de verdad una clase por verbo? ¿Falta una carpeta que apareció sola?                               |
| **Front**    | ¿`src/components/`, `src/pages/` y `src/services/` fueron suficientes, o hubo que inventar una cuarta? Algún `.tsx` quiso importar el cliente HTTP directamente, y por qué?                                                                |
| **Contrato** | ¿El JSON de `6_contracts.md` fue incómodo al pintarlo? Ese es el momento de decirlo: en el paso 1 ya hay cuatro recursos hablándolo                                                                                                      |
| **Las dos**  | ¿Qué se repitió tres veces en una sola rebanada? Eso va a repetirse cuatro veces más                                                                                                                                                      |

**El resultado de la revisión se escribe, pase lo que pase.** Va como decisión
al [`4_research.md`](4_research.md) de la v1, en uno de dos tonos:

- **«Se revisó y se conserva»**, con la razón. No es un trámite: dejar dicho
  por qué la estructura aguanta es lo que evita rediscutirla en la v2.
- **«Se revisó y se cambia esto»**, con la evidencia que lo pide. Entonces se
  actualizan la constitución y el `3_plan.md` **antes** de tocar la segunda
  tabla.

### Por qué la revisión va aquí y no al final

Cambiar la estructura con **un** recurso construido cuesta un recurso. Con los
cinco ya escritos cuesta cinco, y para entonces nadie la cambia: se aguanta. El
paso 0 existe para que la decisión se tome cuando todavía es barata.

Y el límite, para que el paso 0 no se convierta en un rediseño infinito: **sin
evidencia de la rebanada, no se cambia nada.** «Me gustaría más así» no es una
razón; «el servicio de `programa` no hace nada más que reenviar» sí lo es.

### La primera tabla es `programa`

Por tres razones:

- Es la tabla **con más campos** de las cinco: diez, frente a los cinco de la
  siguiente (`area_conocimiento`).
- Es la más rica en **tipos**: fechas de verdad (`DATE`, no texto), enteros con
  límite (`cohortes` y `graduados` ≥ 0), un `CHECK` sobre `tipo` (cuatro
  valores) y un campo opcional (`fecha_cierre`, porque un programa activo no lo
  tiene). Eso hace que el 422 sea demostrable con **cuatro** casos distintos
  (campo faltante, tipo inválido, `fecha_cierre` anterior a la de inicio,
  número negativo), no con uno.
- Tiene **tres historias** (`1`, `2` y `3`: crear, corregir parcial, retirar),
  que recorren el ciclo completo del CRUD en una sola tabla.

Y arranca **vacía**: el script de la base no siembra `programa` (ver
`4_research.md` D7, el Excel no trae las columnas obligatorias). Eso da un
smoke test que recorre el ciclo desde el estado inicial —**204 → crear →
corregir → retirar → 404**— y ejercita el 204 del listado vacío, que una
tabla ya sembrada nunca deja probar.

> **Las otras cuatro no se copian y se pegan.** Se construyen con el patrón que
> el paso 0 dejó aprobado, y cada una entra con su propia verificación. Si
> repetirlo empieza a doler en la cuarta, eso es información —vale una decisión
> en el `4_research.md`—, no una licencia para inventar un molde genérico
> (Artículo 3 de la constitución).

## Reglas del mapa

1. **No se anticipa nada de una versión futura** (Artículo 1 de la
   constitución): en la v1 no aparece una FK, ni un docente, ni un token.
2. **Una versión cerrada no se reabre**: los ajustes van en la siguiente.
3. **Regresión obligatoria**: al cerrar la vN, los criterios de todas las
   versiones anteriores deben seguir pasando.
4. El repositorio siempre muestra la **versión en curso, funcionando**.
5. **La estructura se revisa con un recurso construido, no con cinco.** Es la
   compuerta del paso 0 de la v1, y de aquí en adelante la regla es la
   contraria: una vez aprobada, la estructura no se toca dentro de la misma
   versión.
