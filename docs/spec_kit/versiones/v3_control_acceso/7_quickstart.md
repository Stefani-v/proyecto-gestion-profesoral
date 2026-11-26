# 7_quickstart.md — v3: Control de acceso

## Requisitos

- Docker y Docker Compose instalados.
- Puertos libres: `21463` (SQL Server), `8036` (API), `8034` (frontend).
- `curl` y `jq` para el smoke test.

## Arranque (un solo comando — Artículo 5)

La v3 crea dos tablas y una columna, así que **la primera vez hay que
recrear el volumen**:

```bash
[ -f .env ] || cp .env.example .env
```

El `.env` necesita estas dos variables:

```bash
MSSQL_SA_PASSWORD=TuPasswordSegura123!
JWT_CLAVE=clave-de-demostracion-para-la-v3-cambiar-en-produccion
```

`JWT_CLAVE` debe tener **32 caracteres o más**. Si falta o es corta, la API
se detiene al arrancar con un mensaje claro. En un entorno real se genera
con `openssl rand -base64 48`; la de arriba es solo para la demo local.

```bash
docker compose down -v
docker compose up -d --build
```

Espera ~30 segundos. El servicio `db-init` debe terminar en verde. Si
`db-init` falla, `docker compose logs db-init` dice qué faltó.

> En arranques posteriores, sin cambios de esquema, basta con
> `docker compose up -d --build`. Si se vuelve a tocar el esquema o la
> semilla, se repite `down -v`.

## Verificación del motor

Se usa la contraseña que ya tiene el contenedor `sqlserver` en su entorno.

```bash
docker compose exec -T sqlserver bash -c '
  /opt/mssql-tools18/bin/sqlcmd -S 127.0.0.1 -U sa \
    -P "$MSSQL_SA_PASSWORD" -C -d gestion_profesoral -Q "
      SET NOCOUNT ON;
      SELECT COUNT(*) AS tablas FROM sys.tables;
      SELECT COUNT(*) AS procedimientos FROM sys.procedures;
      SELECT COUNT(*) AS rutas FROM ruta WHERE activo = 1;
      SELECT COUNT(*) AS usuarios FROM usuario WHERE activo = 1;
      SELECT username, LEFT(password, 4) AS prefijo FROM usuario ORDER BY id;
    "
'
```

La variable se expande **dentro** del contenedor, donde
`MSSQL_SA_PASSWORD` ya está definida; el shell del host no necesita
tenerla. La base solo tiene procedimientos del proyecto, por eso
`sys.procedures` cuenta los 98 sin filtrar por nombre.

Esperado:

| Consulta | Resultado |
| -------- | --------- |
| `tablas` | `21` |
| `procedimientos` | `98` |
| `rutas` | `15` |
| `usuarios` | `2` |
| `prefijo` | `$2a$` o `$2b$` en las dos filas |

Si un `prefijo` no empieza con `$2`, la semilla quedó en texto plano y la
v3 está fallada: no se sigue.

## Smoke test — v3

```bash
BASE=http://localhost:8036/api

# ---------- Sin token: todo cerrado ----------
curl -s -o /dev/null -w "sin token docentes: %{http_code}\n" "$BASE/docentes"
# esperado: 401

curl -s -o /dev/null -w "sin token opciones: %{http_code}\n" "$BASE/opciones/programas"
# esperado: 401

curl -s -o /dev/null -w "login anónimo: %{http_code}\n" -X POST "$BASE/login" \
  -H "Content-Type: application/json" -d '{"username":"admin","password":"Admin123!"}'
# esperado: 200

# ---------- Login y /api/yo ----------
TOKEN=$(curl -s -X POST "$BASE/login" -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"Admin123!"}' | jq -r .token)

curl -s "$BASE/yo" -H "Authorization: Bearer $TOKEN" | jq
# esperado: usuario admin, roles ["administrador"], permisos con las 15 claves

TOKEN_GESTOR=$(curl -s -X POST "$BASE/login" -H "Content-Type: application/json" \
  -d '{"username":"gestor","password":"Gestor123!"}' | jq -r .token)

# ---------- 401 vs 403 ----------
curl -s -o /dev/null -w "clave mala: %{http_code}\n" -X POST "$BASE/login" \
  -H "Content-Type: application/json" -d '{"username":"admin","password":"incorrecta"}'
# esperado: 401

curl -s -o /dev/null -w "gestor en usuarios: %{http_code}\n" "$BASE/usuarios" \
  -H "Authorization: Bearer $TOKEN_GESTOR"
# esperado: 403

curl -s -o /dev/null -w "gestor en docentes: %{http_code}\n" "$BASE/docentes" \
  -H "Authorization: Bearer $TOKEN_GESTOR"
# esperado: 200 o 204

# ---------- Token alterado ----------
curl -s -o /dev/null -w "token alterado: %{http_code}\n" "$BASE/yo" \
  -H "Authorization: Bearer ${TOKEN%?}x"
# esperado: 401

# ---------- Alta de usuario ----------
NUEVO=$(curl -s -X POST "$BASE/usuarios" -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" -d '{
    "username": "temporal",
    "password": "Temporal123",
    "email": "temporal@universidad.edu.co",
    "nombreCompleto": "Usuario temporal"
  }')
echo "$NUEVO" | jq
# esperado: 201 con id, sin password y roles []

ID=$(echo "$NUEVO" | jq -r .id)

curl -s -o /dev/null -w "duplicado: %{http_code}\n" -X POST "$BASE/usuarios" \
  -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" -d '{
    "username": "temporal",
    "password": "Temporal123",
    "email": "otro@universidad.edu.co"
  }'
# esperado: 409

curl -s -o /dev/null -w "clave corta: %{http_code}\n" -X POST "$BASE/usuarios" \
  -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" -d '{
    "username": "corta",
    "password": "123",
    "email": "corta@universidad.edu.co"
  }'
# esperado: 422

curl -s -o /dev/null -w "password en PUT: %{http_code}\n" -X PUT "$BASE/usuarios/$ID" \
  -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" -d '{
    "username": "temporal",
    "email": "temporal@universidad.edu.co",
    "password": "OtraClave123"
  }'
# esperado: 422 (campo no editable)

# ---------- Restablecer clave ----------
curl -s -o /dev/null -w "cambiar clave: %{http_code}\n" \
  -X PUT "$BASE/usuarios/$ID/password" \
  -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" \
  -d '{"password":"Temporal456"}'
# esperado: 204

curl -s -o /dev/null -w "login clave nueva: %{http_code}\n" -X POST "$BASE/login" \
  -H "Content-Type: application/json" -d '{"username":"temporal","password":"Temporal456"}'
# esperado: 200

# ---------- Rol de gestor al usuario temporal ----------
ROL_GESTOR=$(curl -s "$BASE/roles?limite=100" -H "Authorization: Bearer $TOKEN" \
  | jq -r '.datos[] | select(.nombre=="gestor") | .id')

curl -s -o /dev/null -w "asignar rol: %{http_code}\n" \
  -X POST "$BASE/usuarios/$ID/roles" \
  -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" \
  -d "{\"rolId\": $ROL_GESTOR}"
# esperado: 201

curl -s -o /dev/null -w "rol repetido: %{http_code}\n" \
  -X POST "$BASE/usuarios/$ID/roles" \
  -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" \
  -d "{\"rolId\": $ROL_GESTOR}"
# esperado: 409

TOKEN_TEMP=$(curl -s -X POST "$BASE/login" -H "Content-Type: application/json" \
  -d '{"username":"temporal","password":"Temporal456"}' | jq -r .token)

curl -s -o /dev/null -w "temporal en docentes: %{http_code}\n" "$BASE/docentes" \
  -H "Authorization: Bearer $TOKEN_TEMP"
# esperado: 200 o 204

# ---------- Criterio 7: permiso revocado en vivo ----------
curl -s -o /dev/null -w "quitar rol: %{http_code}\n" \
  -X DELETE "$BASE/usuarios/$ID/roles/$ROL_GESTOR" \
  -H "Authorization: Bearer $TOKEN"
# esperado: 204

curl -s -o /dev/null -w "mismo token tras revocar: %{http_code}\n" "$BASE/docentes" \
  -H "Authorization: Bearer $TOKEN_TEMP"
# esperado: 403, sin volver a iniciar sesión

# ---------- Roles y permisos ----------
ROL=$(curl -s -X POST "$BASE/roles" -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"nombre":"consulta","descripcion":"Solo lectura"}')
ROL_ID=$(echo "$ROL" | jq -r .id)

curl -s -o /dev/null -w "permisos: %{http_code}\n" \
  -X PUT "$BASE/roles/$ROL_ID/permisos" \
  -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" \
  -d '{"rutas":["interfaz.docentes","interfaz.programas"]}'
# esperado: 200

curl -s "$BASE/roles/$ROL_ID" -H "Authorization: Bearer $TOKEN" | jq '.permisos | length'
# esperado: 2

curl -s -o /dev/null -w "ruta inventada: %{http_code}\n" \
  -X PUT "$BASE/roles/$ROL_ID/permisos" \
  -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" \
  -d '{"rutas":["interfaz.inventada"]}'
# esperado: 422

curl -s -o /dev/null -w "rol con usuario: %{http_code}\n" \
  -X POST "$BASE/usuarios/$ID/roles" \
  -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" \
  -d "{\"rolId\": $ROL_ID}"
# esperado: 201

curl -s -o /dev/null -w "retirar rol en uso: %{http_code}\n" \
  -X DELETE "$BASE/roles/$ROL_ID" -H "Authorization: Bearer $TOKEN"
# esperado: 409

curl -s -o /dev/null -w "quitar pareja: %{http_code}\n" \
  -X DELETE "$BASE/usuarios/$ID/roles/$ROL_ID" \
  -H "Authorization: Bearer $TOKEN"
# esperado: 204

curl -s -o /dev/null -w "retirar rol vacío: %{http_code}\n" \
  -X DELETE "$BASE/roles/$ROL_ID" -H "Authorization: Bearer $TOKEN"
# esperado: 204

# ---------- Invariante del administrador ----------
curl -s -o /dev/null -w "admin se retira: %{http_code}\n" \
  -X DELETE "$BASE/usuarios/1" -H "Authorization: Bearer $TOKEN"
# esperado: 409 (es uno mismo)

curl -s -o /dev/null -w "quitar permisos al único admin: %{http_code}\n" \
  -X PUT "$BASE/roles/1/permisos" \
  -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" \
  -d '{"rutas":["interfaz.docentes"]}'
# esperado: 409 (dejaría el sistema sin administrador)

# ---------- Limpieza ----------
curl -s -o /dev/null -w "retirar temporal: %{http_code}\n" \
  -X DELETE "$BASE/usuarios/$ID" -H "Authorization: Bearer $TOKEN"
# esperado: 204
```

## Swagger

`http://localhost:8036/swagger` abre sin token. El botón **Authorize**
acepta `Bearer` + el token: permite pegar el de `gestor` y ver el `403`
contra `/api/usuarios` desde el navegador, sin `curl`.

## Regresión de la v1 y la v2 (obligatoria)

`docs/pruebas_v2.ps1` ahora inicia sesión como `admin` y envía el token en
cada caso. Los **97 casos** deben seguir pasando con los mismos códigos y
cuerpos:

```bash
pwsh docs/pruebas_v2.ps1
# esperado: 97/97 PASS
```

La colección nueva cubre lo que la v2 no podía probar:

```bash
pwsh docs/pruebas_v3.ps1
# esperado: PASS en login, 401, 403, token vencido, criterio 7,
#           CRUD de usuarios y roles, invariantes y hashes
```

Ambas colecciones crean sus propios datos con claves únicas y los retiran al
final. No dependen del orden entre sí.

## Frontend

1. Abrir `http://localhost:8034`. Sin sesión, la única pantalla es el login.
2. Entrar con `admin` / `Admin123!`: se ven todas las pestañas, incluidos
   **Usuarios** y **Roles**, y el nombre del usuario arriba.
3. Salir y entrar con `gestor` / `Gestor123!`: **no** aparecen Usuarios ni
   Roles; las demás pantallas funcionan igual que en la v2.
4. Con la sesión de `gestor`, abrir la consola del navegador y ejecutar:

```js
fetch("/api/usuarios", {
  headers: { Authorization: "Bearer " + sessionStorage.getItem("token") },
}).then((r) => console.log(r.status));
```

   Debe imprimir `403`. Si imprime `200`, el control estaba en el menú y no
   en el servicio: criterio 9 fallado.
5. Recargar la página: la sesión sigue (misma pestaña). Cerrar la pestaña y
   abrir una nueva: vuelve el login.
6. En **Usuarios**, asignar un rol a un usuario; en **Roles**, marcar y
   desmarcar permisos. Los cambios se reflejan en el menú del usuario
   afectado al volver a entrar.

## Cierre de la versión

```bash
docker compose down -v
docker compose up -d --build
pwsh docs/pruebas_v2.ps1
pwsh docs/pruebas_v3.ps1
cd frontend && npm run build
```

- [ ] Las dos colecciones en verde.
- [ ] `db-init` en verde desde cero.
- [ ] `vite build` sin errores.
- [ ] `9_checklist.md` firmado por una persona.
- [ ] Merge a `main` vía PR, tag `v3`.
