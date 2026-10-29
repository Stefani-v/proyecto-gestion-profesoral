<<<<<<< HEAD
# 7_quickstart.md — v1: Gestión Profesoral

## Requisitos

- Docker y Docker Compose instalados.
- Puertos libres: `21463` (SQL Server), `8036` (API), `8034` (frontend).

## Arranque (un solo comando — Artículo 5)

```bash
cp .env.example .env   # y ajusta la contraseña si quieres
docker compose up -d --build
```

Espera ~30 segundos a que SQL Server termine de inicializar y
`db/gestion_profesoral.sql` cargue las tablas y los catálogos (ver
`4_research.md` D7: solo `area_conocimiento` se siembra con las 218 filas
del script del curso; `programa` arranca vacía).

## Smoke test — recorre los criterios de aceptación

```bash
BASE=http://localhost:8036/api

# Historia 5 — áreas de conocimiento
curl -s $BASE/areas-conocimiento | jq
# esperado: 200, total 218 (el catálogo viene sembrado)

AREA_ID=$(curl -s -X POST $BASE/areas-conocimiento \
  -H "Content-Type: application/json" \
  -d '{"id":"7A01","granArea":"Ciencias Sociales","area":"Educación","disciplina":"Pedagogía"}' | jq -r .id)
echo "área creada: $AREA_ID"
# esperado: 201 con "id": "7A01"

curl -s -X POST $BASE/areas-conocimiento \
  -H "Content-Type: application/json" -d '{"id":"7A02","granArea":"X"}'
# esperado: 422, detalle de "area" y "disciplina" faltantes

curl -s -X POST $BASE/areas-conocimiento \
  -H "Content-Type: application/json" \
  -d '{"id":"1A01","granArea":"Ciencias Sociales","area":"Educación","disciplina":"Pedagogía"}' \
  -o /dev/null -w "%{http_code}\n"
# esperado: 409 (el id "1A01" ya existe en el catálogo)

# Historia 1 y 9 — programas, validaciones
curl -s $BASE/programas -o /dev/null -w "%{http_code}\n"
# esperado: 204 (la tabla arranca vacía — el listado vacío no tiene cuerpo)

PROG_ID=$(curl -s -X POST $BASE/programas -H "Content-Type: application/json" -d '{
  "nombre":"Ingeniería de Sistemas","tipo":"pregrado","nivel":"profesional",
  "fechaInicio":"1998-01-15","ciudad":"Medellín","facultad":"Facultad de Ingenierías"
}' | jq -r .id)
echo "programa creado: $PROG_ID"
# esperado: 201, cohortes y graduados asumidos en 0

curl -s -X POST $BASE/programas -H "Content-Type: application/json" -d '{
  "nombre":"X","tipo":"pregrado","nivel":"y","fechaInicio":"2020-01-01",
  "fechaCierre":"2019-01-01","ciudad":"z","facultad":"w"
}'
# esperado: 422, "La fecha de cierre no puede ser anterior..."

# Historia 2 — corrección parcial
curl -s -X PATCH $BASE/programas/$PROG_ID -H "Content-Type: application/json" -d '{"graduados": 1300}'
# esperado: 200, el resto de campos igual

# Historia 8 — paginación (antes de retirar: así hay datos que paginar)
curl -s "$BASE/programas?limite=abc" -o /dev/null -w "%{http_code}\n"
# esperado: 422
curl -s "$BASE/programas?limite=1" | jq
# esperado: "total": 1 (global, todo lo activo), "limite": 1, "datos" con 1 elemento
curl -s "$BASE/programas?limite=0" -o /dev/null -w "%{http_code}\n"
# esperado: 422 (fuera de rango 1..100)

# Historia 3 — retirar y verificar 404
curl -s -X DELETE $BASE/programas/$PROG_ID -o /dev/null -w "%{http_code}\n"
# esperado: 204
curl -s $BASE/programas/$PROG_ID -o /dev/null -w "%{http_code}\n"
# esperado: 404
curl -s -X DELETE $BASE/programas/$PROG_ID -o /dev/null -w "%{http_code}\n"
# esperado: 404 (segunda vez)

# Historia 6 — términos clave, duplicados y retirados
curl -s -X POST $BASE/terminos-clave -H "Content-Type: application/json" \
  -d '{"termino":"machine learning","terminoIngles":"machine learning"}'
# esperado: 201
curl -s -X POST $BASE/terminos-clave -H "Content-Type: application/json" \
  -d '{"termino":"machine learning","terminoIngles":"otra cosa"}' -o /dev/null -w "%{http_code}\n"
# esperado: 409
curl -s -X DELETE "$BASE/terminos-clave/machine%20learning" -o /dev/null -w "%{http_code}\n"
# esperado: 204 (se retira)
curl -s -X POST $BASE/terminos-clave -H "Content-Type: application/json" \
  -d '{"termino":"machine learning","terminoIngles":"machine learning"}' -o /dev/null -w "%{http_code}\n"
# esperado: 409 (el identificador sigue ocupado aunque esté retirado)

# Historia 4 — redes, url opcional
curl -s -X POST $BASE/redes -H "Content-Type: application/json" \
  -d '{"nombre":"Red de Ejemplo","pais":"Colombia"}'
# esperado: 201, url null

# Historia 7 — líneas de investigación
LINEA_ID=$(curl -s -X POST $BASE/lineas-investigacion -H "Content-Type: application/json" \
  -d '{"nombre":"Sistemas Distribuidos","descripcion":"..."}' | jq -r .id)
echo "línea creada: $LINEA_ID"
# esperado: 201
curl -s -X PATCH $BASE/lineas-investigacion/$LINEA_ID -H "Content-Type: application/json" \
  -d '{"descripcion":"nueva descripción"}'
# esperado: 200
```

## Frontend

Abre `http://localhost:8034`. Debe mostrar las 5 pestañas/listados
(áreas de conocimiento, términos clave, líneas de investigación,
programas, redes), permitir crear/editar desde un formulario, y mostrar
los errores 422 junto al campo correspondiente.

Prueba de resiliencia (Historia 10, criterio 4): detén la API
(`docker compose stop api`) y recarga el frontend — debe abrir igual y
avisar que el servicio no está disponible, sin quedarse en blanco.

## Cierre de la versión

Cuando todo el smoke test anterior pasa:

```bash
git add .
git commit -m "v1: CRUD de las 5 tablas sin FK, API + frontend"
git push origin rama-<tu-nombre>
# abrir PR, el encargado del main revisa y hace merge
git checkout main && git pull
git tag v1
git push origin v1
```
=======
# Quickstart
Smoke test con comandos curl.
>>>>>>> origin/rama-sofia
