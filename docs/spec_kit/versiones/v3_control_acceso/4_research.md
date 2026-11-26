# 4_research.md — v3: Control de acceso

Decisiones numeradas, con su alternativa descartada y la razón. Nada de
esto se re-discute sin volver a este documento primero.

La numeración es **única por versión**: esta usa `D-v3-N`. Las decisiones
de la v1 (`D-v1-N`) y de la v2 (`D-v2-N`) siguen vigentes y están en sus
respectivos `4_research.md`.

## D-v3-1 — Sesión con JWT, no sesión guardada en el servidor

**Alternativa descartada:** una tabla de sesiones con un identificador
opaco y una cookie, o el estado de sesión en memoria del proceso.

**Razón:** HTTP no tiene memoria y la API es un servicio sin estado. Guardar
sesiones obliga a una tabla más, una limpieza periódica y, si algún día hay
más de una instancia, a compartir ese estado. El material fuente pide JWT y
el proyecto es de aula: el token firmado enseña el concepto sin agregar
infraestructura. El costo es que no se puede revocar un token suelto; se
compensa consultando el usuario y sus permisos en cada petición (D-v3-7).

## D-v3-2 — HS256 con clave simétrica, no RS256

**Alternativa descartada:** firmar con RSA (RS256) y publicar la clave
pública.

**Razón:** RS256 sirve cuando hay varios servicios que verifican tokens sin
compartir el secreto. Aquí hay **una** API y **un** emisor: la clave
simétrica es más corta, más rápida y no exige gestionar un par de claves.
`JWT_CLAVE` viaja por variable de entorno, nunca en el repositorio.

## D-v3-3 — El token vive en `sessionStorage` y viaja en `Authorization`

**Alternativa descartada:** `localStorage`, o una cookie `HttpOnly`.

**Razón:** `sessionStorage` muere con la pestaña, que es el alcance que
promete la v3, y no se envía sola en cada petición de terceros. La cookie
`HttpOnly` protege de XSS, pero obliga a defensa CSRF y a configurar
`SameSite`, `Secure` y CORS con credenciales; para una API consumida por
`curl` en la sustentación, `Bearer` es el camino directo. Una XSS sigue
pudiendo leer `sessionStorage`: es un riesgo aceptado y anotado, no
ignorado.

## D-v3-4 — bcrypt con costo 11

**Alternativa descartada:** SHA-256 con salt, PBKDF2 o Argon2id.

**Razón:** SHA-256 es rapidísimo y por eso es inútil contra fuerza bruta;
queda prohibido para contraseñas. Argon2id es la recomendación actual, pero
agrega parámetros de memoria y una dependencia menos conocida. bcrypt es
lento a propósito, trae salt incorporado y tiene costo ajustable: el día que
el hardware mejore se sube el número sin cambiar de algoritmo. Costo 11
toma del orden de 100 ms por verificación, suficiente para frenar ataques y
no para arruinar la demo.

## D-v3-5 — 120 minutos y sin refresh token

**Alternativa descartada:** tokens de 15 minutos con refresh, o tokens de
una semana.

**Razón:** 15 minutos obligan a implementar refresh y rotación, que es otra
versión. Una semana deja demasiado tiempo a un token robado. 120 minutos
cubren una clase y una sustentación, y el material fuente usa ese orden de
magnitud. Vencido el token, se vuelve a entrar: no hay estado que revocar.

## D-v3-6 — El token lleva lo mínimo

**Alternativa descartada:** meter correo, nombre completo, roles y permisos
en el `payload` para ahorrar consultas.

**Razón:** el token está **firmado, no cifrado**; cualquiera que lo vea lee
el contenido en base64. La firma garantiza integridad, no confidencialidad.
`sub`, `username`, emisor, audiencia y fechas alcanzan para identificar la
sesión. Los permisos, además, no pueden ir ahí (D-v3-7).

## D-v3-7 — Los permisos se consultan en cada petición

**Alternativa descartada:** incluir los permisos en el token y confiar en
ellos hasta que venza.

**Razón:** es el criterio 7 de la spec y el error que describe
`CONCEPTOS_CONTROL_DE_ACCESO.md` §3: si a las 09:30 le quitan un rol, el
token emitido a las 09:00 seguiría diciendo que lo tiene hasta las 11:00.
Consultar en cada petición hace que la revocación sea inmediata. El costo es
una consulta por clave primaria contra un `JOIN` pequeño, que es
despreciable frente a la operación real.

## D-v3-8 — `ruta` y `rutarol` son datos, no un mapa en C#

**Alternativa descartada:** un `enum` o un diccionario de permisos en C# y
un `if` por controlador.

**Razón:** RBAC significa que el permiso se le da al rol y se guarda. Si el
mapa vive en el código, cambiar quién entra a una pantalla exige recompilar
y desplegar. Con las tablas, el catálogo se siembra y la asignación se
administra por API. El `JOIN` se escribe **una vez**, en el procedimiento;
repetirlo en C# dejaría la regla en dos sitios.

## D-v3-9 — Un permiso por interfaz, no por verbo

**Alternativa descartada:** `interfaz.docentes` para leer y
`permiso.docentes.crear`, `.editar`, `.eliminar` para escribir.

**Razón:** serían más de 80 claves que nadie va a revisar, y la demostración
del criterio 8 no cambia: alcanza con un rol que no tenga la interfaz. La
granularidad por verbo es útil cuando hay perfiles de solo lectura, que este
proyecto no pide. Queda como trabajo futuro, no como deuda oculta.

## D-v3-10 — Atributos en el controlador y un middleware que los lee

**Alternativa descartada:** llamar `VerificarAcceso` al inicio de cada
método de servicio, o repetir `if (!tienePermiso) return Forbid()` en cada
controlador.

**Razón:** una sola implementación, imposible de olvidar por método y
legible en la firma del controlador (`[RequierePermiso("interfaz.docentes")]`).
El chequeo manual se olvida justo en el endpoint nuevo, que es el que más
riesgo tiene. El middleware es infraestructura y consume `AccesoServicio`,
así que la capa de servicios sigue sin conocer HTTP.

## D-v3-11 — La API no arranca si un controlador no declara acceso

**Alternativa descartada:** confiar en la revisión de código y en la
colección de pruebas.

**Razón:** el proyecto no tiene un proyecto de tests .NET donde poner una
prueba de arquitectura, y el error más probable de la v3 es agregar un
controlador y olvidar el atributo. Recorrer los descriptores de acciones al
arrancar y abortar con un mensaje claro convierte ese olvido en un fallo
inmediato y visible. Es barato y no depende de la memoria de nadie.

## D-v3-12 — El procedimiento devuelve un `estado`, no un booleano

**Alternativa descartada:** un `BIT` de "tiene permiso" y una consulta
aparte para saber si el usuario existe o está activo.

**Razón:** con un booleano, un usuario inactivo y un usuario sin permiso se
ven igual, y no se puede cumplir la diferencia entre `401` y `403`. Con
`desconocido` / `inactivo` / `sin_permiso` / `permitido` se resuelve en una
sola ida a la base y sin condiciones de carrera entre dos consultas.

## D-v3-13 — Las puentes de acceso se retiran lógico y se reactivan

**Alternativa descartada:** aplicar la regla de la v2 (pareja retirada queda
ocupada y repetir da `409`), o borrar físicamente la fila.

**Razón:** el Artículo 4 prohíbe el borrado físico. La regla de la v2
protege un vínculo histórico entre entidades; un rol asignado no es eso: es
un permiso que se concede, se revoca y se puede volver a conceder. Dejar la
pareja ocupada obligaría a inventar un identificador nuevo para el mismo
hecho. Se conserva la fila con `activo = 0` como rastro y la reasignación la
reactiva.

## D-v3-14 — `PUT /roles/{id}/permisos` reemplaza el conjunto

**Alternativa descartada:** `POST` y `DELETE` por cada permiso, como se hace
con los roles de un usuario.

**Razón:** la pantalla de roles es un formulario de casillas: el usuario
marca y desmarca y guarda una vez. Reemplazar el conjunto es una sola
transacción, idempotente y sin estados intermedios (un rol a medio
configurar). Para asignar roles a usuarios sí se usa `POST`/`DELETE` porque
la acción es atómica y se hace desde el detalle del usuario.

## D-v3-15 — La invariante del administrador depende del permiso, no del nombre

**Alternativa descartada:** prohibir retirar el rol llamado
`administrador`.

**Razón:** un rol se puede renombrar y se pueden crear otros con el mismo
permiso. La regla real es "el sistema no puede quedar sin nadie que pueda
administrar usuarios", y eso se consulta por la clave
`interfaz.usuarios`. Así vale para cualquier rol presente o futuro y no
depende de una cadena mágica.

## D-v3-16 — La contraseña tiene su propio endpoint

**Alternativa descartada:** incluir `password` en el `PUT` del usuario, como
un campo más.

**Razón:** `PUT` es reemplazo completo. Si la clave fuera un campo más,
habría que reenviarla en cada edición del nombre o del correo, y el cliente
no la tiene porque la API nunca la devuelve. Un `PUT
/api/usuarios/{id}/password` separa "corregir los datos" de "restablecer la
clave", y permite que el body del usuario rechace `password` con `422`
(campo no editable).

## D-v3-17 — La semilla guarda hashes, dentro del script

**Alternativa descartada:** sembrar contraseñas en claro y "arreglarlas" a
mano después de levantar la pila.

**Razón:** el script es destructivo y `docker compose down -v` lo vuelve a
correr. Cualquier arreglo manual se pierde en la siguiente recreación y deja
la base con texto plano sin que nadie lo note. El hash va en el `INSERT`,
junto al resto de la semilla. Las credenciales de demostración se documentan
en `7_quickstart.md`, no en la base.

## D-v3-18 — Se entra con `username`, no con correo

**Alternativa descartada:** usar `email` como identidad, como hace
`bdfacturas`.

**Razón:** en este esquema `username` ya es `UNIQUE` y es la identidad
natural del usuario; el correo es un dato de contacto que puede cambiar sin
que cambie la persona. Cambiar la identidad a correo obligaría a decidir qué
pasa cuando alguien cambia de correo. El material fuente se adapta, no se
copia (C1 de la spec).

## D-v3-19 — Sin bloqueo por intentos ni rate limiting

**Alternativa descartada:** bloquear la cuenta tras N fallos, o limitar por
IP.

**Razón:** el material no lo pide y en un aula con varios equipos detrás de
la misma red el límite por IP genera falsos positivos. Se reconoce como
riesgo: un atacante puede probar contraseñas sin freno. Queda como trabajo
futuro junto con la recuperación de contraseña y la auditoría de accesos.

## D-v3-20 — El caso de token vencido se prueba firmando uno vencido

**Alternativa descartada:** bajar la vigencia a un minuto y esperar, o
esperar los 120 minutos reales.

**Razón:** esperar hace la suite lenta y frágil; bajar la vigencia en el
entorno de pruebas obliga a una configuración distinta de la de producción.
El script de PowerShell firma un token con `exp` en el pasado usando la
misma `JWT_CLAVE` del `.env`: es determinista, rápido y prueba exactamente
lo que debe probar, que la API rechaza un token vencido.

## D-v3-21 — `/api/opciones` pide token pero no permiso de interfaz

**Alternativa descartada:** exigir el permiso de la pantalla que consume las
opciones, o dejar el endpoint anónimo.

**Razón:** el endpoint es genérico y sirve a todas las pantallas; no tiene
una clave fija que lo represente. Dejarlo anónimo filtraría nombres y claves
de docentes y programas sin sesión. Con token basta: cada pantalla sigue
exigiendo su propio permiso para mostrar los datos que importan, y las
opciones solas no permiten operar nada.

## D-v3-22 — Swagger conserva el botón Authorize

**Alternativa descartada:** desactivar Swagger en la v3 para "no exponer la
API".

**Razón:** es un proyecto de aula y Swagger es la herramienta de
sustentación. El esquema Bearer permite pegar el token de `gestor` y mostrar
el `403` en vivo, que es el criterio 9. Ocultar la documentación no protege
nada: la protección está en cada endpoint (D-v3-10).
