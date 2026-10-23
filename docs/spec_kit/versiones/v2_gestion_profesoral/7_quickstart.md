# 7_quickstart.md — v2: Gestión Profesoral

## Requisitos

- Docker y Docker Compose instalados.
- Puertos libres: `21463` (SQL Server), `8036` (API), `8034` (frontend).
- `curl` y `jq` para el smoke test.

## Arranque (un solo comando — Artículo 5)

La v2 cambia el esquema (`estudios_realizados.id` pasa a `IDENTITY`), así
que **la primera vez hay que recrear el volumen**:

```bash
[ -f .env ] || cp .env.example .env   # no pisa un .env existente
docker compose down -v
docker compose up -d --build
```

Espera ~30 segundos a que SQL Server cargue las tablas, los procedimientos
y el disparador. El servicio `db-init` debe terminar en verde.

> En arranques posteriores, sin cambios de esquema, basta con
> `docker compose up -d --build`. Si se vuelve a tocar el esquema, se repite
> `down -v`.

## Verificación del motor (procedimientos y disparador)

Se usa la contraseña que ya tiene el contenedor `mssql` en su entorno:

```bash
docker compose exec -T mssql sh -c "
  /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa \
    -P \"\$MSSQL_SA_PASSWORD\" -C -d gestion_profesoral \
    -Q \"SET NOCOUNT ON; SELECT COUNT(*) FROM sys.procedures WHERE name LIKE 'sp[_]%';\"
"
# esperado: 80 (16 tablas × 5 verbos)

docker compose exec -T mssql sh -c "
  /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa \
    -P \"\$MSSQL_SA_PASSWORD\" -C -d gestion_profesoral \
    -Q \"SET NOCOUNT ON; SELECT name FROM sys.triggers WHERE name = 'trg_estudios_realizados_total';\"
"
# esperado: una fila con el nombre del disparador
```

## Smoke test — v2

```bash
BASE=http://localhost:8036/api

# ---------- Opciones para desplegables ----------
curl -s "$BASE/opciones/programas" -w "\nHTTP %{http_code}\n"
# esperado: 200 con {datos:[{clave,etiqueta}]}, o 204 sin cuerpo si no hay
# programas activos (no se usa jq aquí para tolerar el 204)

curl -s "$BASE/opciones/lineas-investigacion" -w "\nHTTP %{http_code}\n"
# esperado: 200 con las líneas activas, o 204 sin cuerpo

curl -s "$BASE/opciones/no-existe" -o /dev/null -w "%{http_code}\n"
# esperado: 404

# ---------- Docente ----------
DOCENTE=$(curl -s -X POST $BASE/docentes -H "Content-Type: application/json" -d '{
  "cedula": 1017245,
  "nombres": "Ana",
  "apellidos": "Torres Gómez",
  "genero": "F",
  "cargo": "Profesora",
  "fechaNacimiento": "1985-04-12",
  "correo": "ana.torres@universidad.edu.co",
  "telefono": "3001234567",
  "urlCvlac": "https://cvlac.example/ana",
  "escalafon": "Asociado",
  "perfil": "Doctora en Educación.",
  "catMinciencia": "Senior",
  "convMinciencia": "Sí",
  "nacionalidad": "Colombiana",
  "lineaInvestigacionPrincipal": null
}')
echo "$DOCENTE" | jq
# esperado: 201, totalEstudios 0, fechaActualizacion = hoy

curl -s -X POST $BASE/docentes -H "Content-Type: application/json" -d '{
  "cedula": 1017245, "nombres": "Otra", "apellidos": "Persona",
  "genero": "F", "cargo": "Docente", "fechaNacimiento": "1990-01-01",
  "correo": "otra@x.edu", "telefono": "300", "urlCvlac": "https://x",
  "escalafon": "Junior", "perfil": "Perfil", "convMinciencia": "No",
  "nacionalidad": "Colombiana"
}' -o /dev/null -w "%{http_code}\n"
# esperado: 409 (cédula duplicada)

curl -s -X POST $BASE/docentes -H "Content-Type: application/json" -d '{
  "cedula": 1017999, "nombres": "Sin", "apellidos": "Nacimiento",
  "genero": "M", "cargo": "Docente", "fechaNacimiento": "2999-01-01",
  "correo": "x@x.edu", "telefono": "300", "urlCvlac": "https://x",
  "escalafon": "Junior", "perfil": "Perfil", "convMinciencia": "No",
  "nacionalidad": "Colombiana"
}' -o /dev/null -w "%{http_code}\n"
# esperado: 422 (fecha de nacimiento futura)

# ---------- Línea de investigación: 409 con docente activo ----------
LINEA_ID=$(curl -s -X POST $BASE/lineas-investigacion -H "Content-Type: application/json" -d '{
  "nombre": "Línea de Prueba v2",
  "descripcion": "Línea para probar el 409."
}' | jq -r .id)
# esperado: 201

curl -s -X PATCH $BASE/docentes/1017245 -H "Content-Type: application/json" \
  -d "{\"lineaInvestigacionPrincipal\":$LINEA_ID}" -o /dev/null -w "%{http_code}\n"
# esperado: 200

curl -s -X DELETE $BASE/lineas-investigacion/$LINEA_ID -o /dev/null -w "%{http_code}\n"
# esperado: 409 (la línea principal de un docente activo bloquea el retiro)

curl -s -X PATCH $BASE/docentes/1017245 -H "Content-Type: application/json" \
  -d '{"lineaInvestigacionPrincipal":null}' -o /dev/null -w "%{http_code}\n"
# esperado: 200

curl -s -X DELETE $BASE/lineas-investigacion/$LINEA_ID -o /dev/null -w "%{http_code}\n"
# esperado: 204

# ---------- Detalle en lote: dos estudios en UNA petición ----------
curl -s -X POST $BASE/docentes/1017245/estudios-realizados \
  -H "Content-Type: application/json" -d '{
  "filas": [
    {
      "titulo": "Maestría en Educación",
      "universidad": "Universidad de Antioquia",
      "fecha": "2010-06-30",
      "tipo": "maestria",
      "ciudad": "Medellín",
      "insAcreditada": true,
      "metodologia": "Presencial",
      "perfilEgresado": "Magíster en Educación.",
      "pais": "Colombia"
    },
    {
      "titulo": "Especialización en Pedagogía",
      "universidad": "Universidad de Antioquia",
      "fecha": "2008-11-30",
      "tipo": "especializacion",
      "ciudad": "Medellín",
      "insAcreditada": false,
      "metodologia": "Presencial",
      "perfilEgresado": "Especialista en Pedagogía.",
      "pais": "Colombia"
    }
  ]
}' | jq
# esperado: 201 con {datos:[...]} y dos ids

curl -s $BASE/docentes/1017245 | jq '.totalEstudios, (.estudiosRealizados | length)'
# esperado: 2 y 2 (el total lo puso el disparador)

# ---------- Tercer estudio por la ruta propia ----------
ESTUDIO=$(curl -s -X POST $BASE/estudios-realizados -H "Content-Type: application/json" -d '{
  "titulo": "Doctorado en Educación",
  "universidad": "Universidad Nacional",
  "fecha": "2015-11-30",
  "tipo": "doctorado",
  "ciudad": "Bogotá",
  "docente": 1017245,
  "insAcreditada": true,
  "metodologia": "Presencial",
  "perfilEgresado": "Investigador educativo.",
  "pais": "Colombia"
}')
ESTUDIO_ID=$(echo "$ESTUDIO" | jq -r .id)
echo "estudio: $ESTUDIO_ID"
# esperado: 201 con id asignado por IDENTITY

curl -s $BASE/docentes/1017245 | jq '.totalEstudios'
# esperado: 3

# ---------- Retirar un estudio: el disparador vuelve a contar ----------
curl -s -X DELETE $BASE/estudios-realizados/$ESTUDIO_ID -o /dev/null -w "%{http_code}\n"
# esperado: 204

curl -s $BASE/docentes/1017245 | jq '.totalEstudios'
# esperado: 2 (el borrado lógico es un UPDATE y el disparador lo ve)

# ---------- Retirar el maestro con detalle activo ----------
curl -s -X DELETE $BASE/docentes/1017245 -o /dev/null -w "%{http_code}\n"
# esperado: 409 (todavía tiene estudios activos)

# ---------- Hijo con padre inexistente ----------
curl -s -X POST $BASE/estudios-realizados -H "Content-Type: application/json" -d '{
  "titulo": "Estudio huérfano", "universidad": "X", "fecha": "2020-01-01",
  "tipo": "maestria", "ciudad": "X", "docente": 999999,
  "insAcreditada": false, "metodologia": "X", "perfilEgresado": "X",
  "pais": "X"
}' -o /dev/null -w "%{http_code}\n"
# esperado: 409 (nunca 500)

# ---------- Evaluaciones, experiencias y reconocimientos en lote ----------
curl -s -X POST $BASE/docentes/1017245/evaluaciones-docente \
  -H "Content-Type: application/json" -d '{
  "filas": [
    { "calificacion": 4.5, "semestre": "2025-2" },
    { "calificacion": 4.8, "semestre": "2026-1" }
  ]
}' -o /dev/null -w "%{http_code}\n"
# esperado: 201

curl -s -X POST $BASE/docentes/1017245/evaluaciones-docente \
  -H "Content-Type: application/json" -d '{
  "filas": [ { "calificacion": -1, "semestre": "2026-2" } ]
}' -o /dev/null -w "%{http_code}\n"
# esperado: 422 (calificación negativa); no se guarda ninguna fila

curl -s -X POST $BASE/docentes/1017245/experiencias \
  -H "Content-Type: application/json" -d '{
  "filas": [ {
    "nombreCargo": "Docente de planta",
    "institucion": "Universidad Nacional",
    "tipo": "Docencia",
    "fechaInicio": "2010-01-15",
    "fechaFin": null
  } ]
}' -o /dev/null -w "%{http_code}\n"
# esperado: 201

curl -s -X POST $BASE/docentes/1017245/experiencias \
  -H "Content-Type: application/json" -d '{
  "filas": [ {
    "nombreCargo": "Cargo inválido",
    "institucion": "X",
    "tipo": "Docencia",
    "fechaInicio": "2020-01-01",
    "fechaFin": "2019-01-01"
  } ]
}' -o /dev/null -w "%{http_code}\n"
# esperado: 422 (fechaFin anterior)

curl -s -X POST $BASE/docentes/1017245/reconocimientos \
  -H "Content-Type: application/json" -d '{
  "filas": [ {
    "tipo": "Premio",
    "fecha": "2020-06-01",
    "institucion": "Ministerio de Educación",
    "nombre": "Mejor docente",
    "ambito": "Nacional"
  } ]
}' -o /dev/null -w "%{http_code}\n"
# esperado: 201

# ---------- Tabla puente con atributos ----------
# Se crea un programa para que la prueba no dependa de datos previos.
PROGRAMA_ID=$(curl -s -X POST $BASE/programas -H "Content-Type: application/json" -d '{
  "nombre":"Programa de Prueba v2","tipo":"pregrado","nivel":"profesional",
  "fechaInicio":"2000-01-15","ciudad":"Medellín","facultad":"Facultad de Prueba"
}' | jq -r .id)
# esperado: 201

curl -s -X POST $BASE/vinculaciones-docente -H "Content-Type: application/json" -d "{
  \"docente\": 1017245, \"programa\": $PROGRAMA_ID,
  \"dedicacion\": \"Tiempo completo\", \"modalidad\": \"Presencial\",
  \"fechaIngreso\": \"2018-01-20\", \"fechaSalida\": null
}" -o /dev/null -w "%{http_code}\n"
# esperado: 201

curl -s -X POST $BASE/vinculaciones-docente -H "Content-Type: application/json" -d "{
  \"docente\": 1017245, \"programa\": $PROGRAMA_ID,
  \"dedicacion\": \"Tiempo completo\", \"modalidad\": \"Presencial\",
  \"fechaIngreso\": \"2018-01-20\", \"fechaSalida\": null
}" -o /dev/null -w "%{http_code}\n"
# esperado: 409 (pareja repetida)

curl -s -X DELETE $BASE/programas/$PROGRAMA_ID -o /dev/null -w "%{http_code}\n"
# esperado: 409 (la vinculación activa bloquea el retiro; regla de la v1 en la v2)

# ---------- Tabla puente sin atributos ----------
TERMINO=$(curl -s -X POST $BASE/terminos-clave -H "Content-Type: application/json" \
  -d '{"termino":"machine learning","terminoIngles":"machine learning"}' | jq -r .termino)

curl -s -X POST $BASE/intereses-futuros -H "Content-Type: application/json" \
  -d "{\"docente\":1017245,\"terminoClave\":\"$TERMINO\"}" -o /dev/null -w "%{http_code}\n"
# esperado: 201

curl -s -X POST $BASE/intereses-futuros -H "Content-Type: application/json" \
  -d "{\"docente\":1017245,\"terminoClave\":\"$TERMINO\"}" -o /dev/null -w "%{http_code}\n"
# esperado: 409 (pareja repetida)

curl -s -X PUT "$BASE/intereses-futuros/1017245/machine%20learning" \
  -H "Content-Type: application/json" -d '{}' -o /dev/null -w "%{http_code}\n"
# esperado: 405 (la pareja no se edita)

# ---------- Tabla puente con atributos: red_docente ----------
RED_ID=$(curl -s -X POST $BASE/redes -H "Content-Type: application/json" \
  -d '{"nombre":"Red de Prueba","pais":"Colombia"}' | jq -r .idr)

curl -s -X POST $BASE/redes-docente -H "Content-Type: application/json" -d "{
  \"red\": $RED_ID, \"docente\": 1017245,
  \"fechaInicio\": \"2020-02-01\", \"fechaFin\": null,
  \"actDestacadas\": \"Participación en congresos.\"
}" -o /dev/null -w "%{http_code}\n"
# esperado: 201

curl -s -X POST $BASE/redes-docente -H "Content-Type: application/json" -d "{
  \"red\": $RED_ID, \"docente\": 1017245,
  \"fechaInicio\": \"2020-02-01\", \"fechaFin\": null,
  \"actDestacadas\": \"Otra vez.\"
}" -o /dev/null -w "%{http_code}\n"
# esperado: 409 (pareja repetida)

curl -s -X PATCH "$BASE/redes-docente/$RED_ID/1017245" \
  -H "Content-Type: application/json" \
  -d '{"actDestacadas":"Actualizada."}' -o /dev/null -w "%{http_code}\n"
# esperado: 200

# ---------- Tabla puente sin atributos: estudio_ac ----------
ESTUDIO_DETALLE=$(curl -s $BASE/docentes/1017245 | jq -r '.estudiosRealizados[0].id')

curl -s -X POST $BASE/estudios-area -H "Content-Type: application/json" -d "{
  \"estudio\": $ESTUDIO_DETALLE, \"areaConocimiento\": \"1A01\"
}" -o /dev/null -w "%{http_code}\n"
# esperado: 201

curl -s -X POST $BASE/estudios-area -H "Content-Type: application/json" -d "{
  \"estudio\": $ESTUDIO_DETALLE, \"areaConocimiento\": \"1A01\"
}" -o /dev/null -w "%{http_code}\n"
# esperado: 409 (pareja repetida)

curl -s -X PUT "$BASE/estudios-area/$ESTUDIO_DETALLE/1A01" \
  -H "Content-Type: application/json" -d '{}' -o /dev/null -w "%{http_code}\n"
# esperado: 405 (la pareja no se edita)

# ---------- Uno a uno: apoyo y beca ----------
# (ESTUDIO_DETALLE ya quedó definido arriba)

curl -s -X POST $BASE/apoyos-profesorales -H "Content-Type: application/json" -d "{
  \"estudios\": $ESTUDIO_DETALLE,
  \"conApoyo\": true, \"institucion\": \"Colciencias\", \"tipo\": \"Beca\"
}" -o /dev/null -w "%{http_code}\n"
# esperado: 201

curl -s -X POST $BASE/apoyos-profesorales -H "Content-Type: application/json" -d "{
  \"estudios\": $ESTUDIO_DETALLE,
  \"conApoyo\": true, \"institucion\": \"Colciencias\", \"tipo\": \"Beca\"
}" -o /dev/null -w "%{http_code}\n"
# esperado: 409 (ya hay una fila activa para ese estudio)

curl -s -X POST $BASE/becas -H "Content-Type: application/json" -d "{
  \"estudios\": $ESTUDIO_DETALLE,
  \"tipo\": \"Beca completa\", \"institucion\": \"Universidad Nacional\",
  \"fechaInicio\": \"2012-01-15\", \"fechaFin\": \"2015-11-30\"
}" -o /dev/null -w "%{http_code}\n"
# esperado: 201

# ---------- Detalle completo del docente ----------
curl -s $BASE/docentes/1017245 | jq '{
  totalEstudios,
  estudios: (.estudiosRealizados | length),
  evaluaciones: (.evaluacionesDocente | length),
  experiencias: (.experiencias | length),
  reconocimientos: (.reconocimientos | length)
}'
# esperado: totalEstudios 2 y las cuatro colecciones con datos

# ---------- Reactivación de una fila inactiva ----------
curl -s -X DELETE $BASE/apoyos-profesorales/$ESTUDIO_DETALLE -o /dev/null -w "%{http_code}\n"
# esperado: 204

curl -s -X POST $BASE/apoyos-profesorales -H "Content-Type: application/json" -d "{
  \"estudios\": $ESTUDIO_DETALLE,
  \"conApoyo\": true, \"institucion\": \"Colciencias\", \"tipo\": \"Beca\"
}" -o /dev/null -w "%{http_code}\n"
# esperado: 200 (reactiva la fila inactiva)

# ---------- 409 de la v1: maestros con asociaciones v2 activas ----------
# En este punto la vinculación, la red docente, el interés y el área del
# estudio siguen activos, así que los cuatro maestros de la v1 no se pueden
# retirar (C5).
curl -s -X DELETE $BASE/programas/$PROGRAMA_ID -o /dev/null -w "programa: %{http_code}\n"
# esperado: 409 (tiene docente_departamento activo)

curl -s -X DELETE $BASE/redes/$RED_ID -o /dev/null -w "red: %{http_code}\n"
# esperado: 409 (tiene red_docente activa)

curl -s -X DELETE "$BASE/terminos-clave/machine%20learning" -o /dev/null -w "término: %{http_code}\n"
# esperado: 409 (tiene intereses_futuros activo)

curl -s -X DELETE $BASE/areas-conocimiento/1A01 -o /dev/null -w "área: %{http_code}\n"
# esperado: 409 (tiene estudio_ac activo)

# ---------- Retirar el detalle y después el maestro ----------
# Primero se retiran los uno a uno; el estudio no se puede retirar con ellos activos.
curl -s -X DELETE $BASE/becas/$ESTUDIO_DETALLE -o /dev/null -w "beca: %{http_code}\n"
# esperado: 204

curl -s -X DELETE $BASE/apoyos-profesorales/$ESTUDIO_DETALLE -o /dev/null -w "apoyo: %{http_code}\n"
# esperado: 204

curl -s -X DELETE "$BASE/estudios-area/$ESTUDIO_DETALLE/1A01" \
  -o /dev/null -w "área del estudio: %{http_code}\n"
# esperado: 204

curl -s -X DELETE $BASE/estudios-realizados/$ESTUDIO_DETALLE -o /dev/null -w "estudio: %{http_code}\n"
# esperado: 204

for ID in $(curl -s $BASE/docentes/1017245/estudios-realizados | jq -r '.datos[].id'); do
  curl -s -X DELETE $BASE/estudios-realizados/$ID -o /dev/null -w "estudio $ID: %{http_code}\n"
done
# esperado: 204 por cada estudio restante

for ID in $(curl -s $BASE/docentes/1017245/evaluaciones-docente | jq -r '.datos[].id'); do
  curl -s -X DELETE $BASE/evaluaciones-docente/$ID -o /dev/null -w "evaluación $ID: %{http_code}\n"
done
# esperado: 204 por cada evaluación

for ID in $(curl -s $BASE/docentes/1017245/experiencias | jq -r '.datos[].id'); do
  curl -s -X DELETE $BASE/experiencias/$ID -o /dev/null -w "experiencia $ID: %{http_code}\n"
done
# esperado: 204 por cada experiencia

for ID in $(curl -s $BASE/docentes/1017245/reconocimientos | jq -r '.datos[].id'); do
  curl -s -X DELETE $BASE/reconocimientos/$ID -o /dev/null -w "reconocimiento $ID: %{http_code}\n"
done
# esperado: 204 por cada reconocimiento

# La vinculación se retira antes que el programa y antes que el docente.
curl -s -X DELETE "$BASE/vinculaciones-docente/1017245/$PROGRAMA_ID" \
  -o /dev/null -w "vinculación: %{http_code}\n"
# esperado: 204

curl -s -X DELETE $BASE/programas/$PROGRAMA_ID -o /dev/null -w "programa: %{http_code}\n"
# esperado: 204

# Y la pareja de intereses futuros también es una asociación activa.
curl -s -X DELETE "$BASE/intereses-futuros/1017245/machine%20learning" \
  -o /dev/null -w "interés: %{http_code}\n"
# esperado: 204

# La red docente también bloquea el retiro del docente.
curl -s -X DELETE "$BASE/redes-docente/$RED_ID/1017245" \
  -o /dev/null -w "red docente: %{http_code}\n"
# esperado: 204

curl -s -X DELETE $BASE/docentes/1017245 -o /dev/null -w "%{http_code}\n"
# esperado: 204 cuando ya no queda detalle ni asociación activa

# La red de prueba de la v1 ya no tiene docentes activos.
curl -s -X DELETE $BASE/redes/$RED_ID -o /dev/null -w "red: %{http_code}\n"
# esperado: 204

curl -s $BASE/docentes/1017245 -o /dev/null -w "%{http_code}\n"
# esperado: 404
```

> Los pasos de retiro del final dependen del orden real de los datos. Si un
> estudio tiene apoyo, beca o área activos, o si el docente tiene
> vinculación, interés o red activos, la API responde `409` hasta
> retirarlos; eso también es parte de la prueba.

## Regresión de la v1 (obligatoria)

La v1 debe seguir dando los mismos códigos, ahora a través de
procedimientos:

```bash
BASE=http://localhost:8036/api

# Listado vacío de programa (si no se han creado)
curl -s $BASE/programas -o /dev/null -w "%{http_code}\n"
# esperado: 204 o 200 con datos, según el estado

PROG_ID=$(curl -s -X POST $BASE/programas -H "Content-Type: application/json" -d '{
  "nombre":"Ingeniería de Sistemas","tipo":"pregrado","nivel":"profesional",
  "fechaInicio":"1998-01-15","ciudad":"Medellín","facultad":"Facultad de Ingenierías"
}' | jq -r .id)
# esperado: 201 y cohortes/graduados en 0

curl -s -X PATCH $BASE/programas/$PROG_ID -H "Content-Type: application/json" -d '{"graduados": 1300}' | jq '.graduados'
# esperado: 1300

curl -s -X POST $BASE/programas -H "Content-Type: application/json" -d '{
  "nombre":"X","tipo":"pregrado","nivel":"y","fechaInicio":"2020-01-01",
  "fechaCierre":"2019-01-01","ciudad":"z","facultad":"w"
}' -o /dev/null -w "%{http_code}\n"
# esperado: 422

curl -s "$BASE/programas?limite=abc" -o /dev/null -w "%{http_code}\n"
# esperado: 422

curl -s -X DELETE $BASE/programas/$PROG_ID -o /dev/null -w "%{http_code}\n"
# esperado: 204

curl -s $BASE/programas/$PROG_ID -o /dev/null -w "%{http_code}\n"
# esperado: 404

# Términos clave: duplicado y retirado (se usa un término distinto al del
# smoke test de la v2 para que la corrida sea limpia)
curl -s -X POST $BASE/terminos-clave -H "Content-Type: application/json" \
  -d '{"termino":"nlp","terminoIngles":"natural language processing"}' -o /dev/null -w "%{http_code}\n"
# esperado: 201

curl -s -X DELETE "$BASE/terminos-clave/nlp" -o /dev/null -w "%{http_code}\n"
# esperado: 204

curl -s -X POST $BASE/terminos-clave -H "Content-Type: application/json" \
  -d '{"termino":"nlp","terminoIngles":"natural language processing"}' -o /dev/null -w "%{http_code}\n"
# esperado: 409 (el identificador retirado sigue ocupado)

# Áreas, líneas y redes: CRUD mínimo
curl -s $BASE/areas-conocimiento | jq '.total'
# esperado: 218

curl -s -X POST $BASE/redes -H "Content-Type: application/json" \
  -d '{"nombre":"Red de Ejemplo","pais":"Colombia"}' -o /dev/null -w "%{http_code}\n"
# esperado: 201
```

## Frontend

Abre `http://localhost:8034`.

Debe:

1. Mostrar las 5 pestañas de la v1 y las nuevas pantallas de la v2.
2. En el formulario de docente, cargar la línea de investigación de un
   desplegable con nombres y permitir «(ninguna)» → `null`.
3. Al abrir un docente, mostrar sus estudios, evaluaciones, experiencias y
   reconocimientos en la misma pantalla.
4. Permitir agregar varios estudios de una vez y guardarlos en un solo
   envío.
5. Al abrir un estudio, mostrar y editar su apoyo profesional y su beca.
6. En las tablas puente sin atributos, mostrar solo «asignar» y «retirar»
   (sin «editar»).
7. Mostrar los errores 409 y 422 como mensajes en castellano, sin códigos
   HTTP, sin «PUT/PATCH/FK» y sin nombres de tablas.
8. Abrir y avisar si la API está apagada (`docker compose stop api`).

## Cierre de la versión

Cuando todo el smoke test y la regresión pasan:

```bash
git add .
git commit -m "v2: 11 tablas con FK, CRUD por procedimientos y disparador"
git push origin rama-<tu-nombre>
# abrir PR, revisión y merge
git checkout main && git pull
git tag v2
git push origin v2
```
