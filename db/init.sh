#!/bin/bash
# ==============================================================
# Inicializador de SQL Server. SQL Server NO ejecuta los scripts que se le
# monten: alguien tiene que conectarse y correrlos. El entrypoint del servicio
# `sqlserver` lo invoca en cada arranque; es idempotente.
# La contraseña llega por MSSQL_SA_PASSWORD, no está escrita aquí.
#
# Derivado del init de Stefania, con 4 arreglos acordados:
#   1) SERVER=sqlserver: es el nombre real del servicio en docker-compose.yml
#      y el que resuelve DNS dentro de la red del compose.
#   2) Espera a que el motor acepte CONSULTAS, no solo que abra el puerto
#      (el 1433 abre antes de que termine la recuperación).
#   3) Chequea las TABLAS y la semilla, no solo la base: si la carga se
#      cayó a mitad, el próximo up la repara en vez de salir en verde
#      con la base rota.
#   4) -b en cada sqlcmd: una sentencia fallida = código de error = la carga
#      falla en vez de decir "Listo" con errores adentro.
# ==============================================================
set -e

SQLCMD=/opt/mssql-tools18/bin/sqlcmd
SERVER=sqlserver
DB=gestion_profesoral

# Contrato de carga de este script (v3): 21 tablas, 218 áreas de catálogo
# y la semilla de acceso (15 rutas, 2 roles, 2 usuarios y 28 parejas
# rol-ruta). Si el .sql cambia de escala, cambia aquí.
TABLAS_ESPERADAS=21
CATALOGO_ESPERADO=218
SP_TOTAL_ESPERADOS=98
TRIGGER_ESPERADO=1
RUTAS_ESPERADAS=15
USUARIOS_ESPERADOS=2
RUTAROL_ESPERADAS=28

# Sin contraseña no hay nada que hacer: fallar aquí, con mensaje claro, es
# mejor que a mitad de una carga.
PASSWORD="${MSSQL_SA_PASSWORD:?La variable MSSQL_SA_PASSWORD no llegó (¿falta el .env?)}"

# --- 1) Esperar a que el motor acepte consultas ---
echo "[init] Esperando a que SQL Server acepte consultas..."
listo=0
for intento in $(seq 1 60); do                      # hasta 60 intentos = 120 s
  if $SQLCMD -S $SERVER -U sa -P "$PASSWORD" -C -h -1 -W \
       -Q "SET NOCOUNT ON; SELECT 1" >/dev/null 2>&1; then
    listo=1
    break
  fi
  echo "[init]   intento $intento/60 — aún no responde"
  sleep 2
done

if [ "$listo" -ne 1 ]; then
  echo "[init] ERROR: SQL Server no respondió tras 120 segundos." >&2
  echo "[init]        Revisa MSSQL_SA_PASSWORD en .env y: docker compose logs sqlserver" >&2
  exit 1
fi

# --- 2) Crear la base si no existe ---
EXISTE=$($SQLCMD -S $SERVER -U sa -P "$PASSWORD" -C -h -1 -W -b \
  -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM sys.databases WHERE name = '$DB'")
if [ "$EXISTE" = "1" ]; then
  echo "[init] La base $DB ya existe."
else
  echo "[init] Creando la base $DB..."
  $SQLCMD -S $SERVER -U sa -P "$PASSWORD" -C -b -Q "CREATE DATABASE $DB"
fi

# --- 2b) Esperar a que la base acepte conexiones ---
# Tras CREATE DATABASE (o al recuperar una base existente) el motor puede
# tardar unos segundos en dejar entrar con -d $DB; sin esta espera el primer
# sqlcmd falla con "Cannot open database" y aborta la carga.
listo_db=0
for intento in $(seq 1 60); do
  if $SQLCMD -S $SERVER -U sa -P "$PASSWORD" -C -h -1 -W -b -d $DB \
       -Q "SET NOCOUNT ON; SELECT 1" >/dev/null 2>&1; then
    listo_db=1
    break
  fi
  echo "[init]   esperando la base $DB ($intento/60)..."
  sleep 1
done

if [ "$listo_db" -ne 1 ]; then
  echo "[init] ERROR: la base $DB no aceptó conexiones tras 60 segundos." >&2
  exit 1
fi

# --- 3) Cargar el esquema SOLO si la base no está completa ---
# La pregunta no es "¿existe la base?" sino "¿está cargada?": si la base se
# creó pero el .sql se cayó a mitad (tablas de más o de menos, o el
# catálogo sin sembrar), aquí se vuelve a intentar. El .sql empieza con
# DROP IF EXISTS, así que un reintento deja estado limpio, no duplicado.
HAY=$($SQLCMD -S $SERVER -U sa -P "$PASSWORD" -C -h -1 -W -b -d $DB \
  -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM sys.tables")

ESQUEMA_COMPLETO=0
if [ "$HAY" -eq "$TABLAS_ESPERADAS" ]; then
  # Tablas completas: falta ver que el catálogo esté sembrado.
  FILAS=$($SQLCMD -S $SERVER -U sa -P "$PASSWORD" -C -h -1 -W -b -d $DB \
    -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM area_conocimiento")
  if [ "$FILAS" -eq "$CATALOGO_ESPERADO" ]; then
    ESQUEMA_COMPLETO=1
    echo "[init] Esquema completo ($HAY tablas, $FILAS áreas): no se recarga."
  fi
fi

if [ "$ESQUEMA_COMPLETO" -eq 0 ]; then
  echo "[init] Ejecutando gestion_profesoral.sql (21 tablas, catálogo y semilla de acceso)..."
  $SQLCMD -S $SERVER -U sa -P "$PASSWORD" -C -b -d $DB -i /scripts/gestion_profesoral.sql
fi

# --- 3b) Procedimientos almacenados y disparadores ---
# Se aplican SIEMPRE, después del esquema: son CREATE OR ALTER, así que
# reejecutarlos no duplica nada y deja entrar los bloques nuevos del equipo.
for archivo in /scripts/sp_*.sql; do
  [ -e "$archivo" ] || continue
  echo "[init] Ejecutando $(basename "$archivo")..."
  $SQLCMD -S $SERVER -U sa -P "$PASSWORD" -C -b -d $DB -i "$archivo"
done

# --- 4) Verificación final: la semilla que exige el smoke test ---
HAY_FINAL=$($SQLCMD -S $SERVER -U sa -P "$PASSWORD" -C -h -1 -W -b -d $DB \
  -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM sys.tables")
FILAS_FINAL=$($SQLCMD -S $SERVER -U sa -P "$PASSWORD" -C -h -1 -W -b -d $DB \
  -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM area_conocimiento")
SP_FINAL=$($SQLCMD -S $SERVER -U sa -P "$PASSWORD" -C -h -1 -W -b -d $DB \
  -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM sys.procedures WHERE name LIKE 'sp[_]%'" 2>/dev/null || echo 0)
TRG_FINAL=$($SQLCMD -S $SERVER -U sa -P "$PASSWORD" -C -h -1 -W -b -d $DB \
  -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM sys.triggers WHERE name = 'trg_estudios_realizados_total'" 2>/dev/null || echo 0)
RUTAS_FINAL=$($SQLCMD -S $SERVER -U sa -P "$PASSWORD" -C -h -1 -W -b -d $DB \
  -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM ruta WHERE activo = 1" 2>/dev/null || echo 0)
USUARIOS_FINAL=$($SQLCMD -S $SERVER -U sa -P "$PASSWORD" -C -h -1 -W -b -d $DB \
  -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM usuario WHERE activo = 1" 2>/dev/null || echo 0)
RUTAROL_FINAL=$($SQLCMD -S $SERVER -U sa -P "$PASSWORD" -C -h -1 -W -b -d $DB \
  -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM rutarol WHERE activo = 1" 2>/dev/null || echo 0)
HASHES_FINAL=$($SQLCMD -S $SERVER -U sa -P "$PASSWORD" -C -h -1 -W -b -d $DB \
  -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM usuario WHERE password LIKE '\$2%'" 2>/dev/null || echo 0)

if [ "$HAY_FINAL" -ne "$TABLAS_ESPERADAS" ] || [ "$FILAS_FINAL" -ne "$CATALOGO_ESPERADO" ] \
   || [ "$SP_FINAL" -lt "$SP_TOTAL_ESPERADOS" ] || [ "$TRG_FINAL" -lt "$TRIGGER_ESPERADO" ] \
   || [ "$RUTAS_FINAL" -ne "$RUTAS_ESPERADAS" ] || [ "$USUARIOS_FINAL" -ne "$USUARIOS_ESPERADOS" ] \
   || [ "$RUTAROL_FINAL" -ne "$RUTAROL_ESPERADAS" ] || [ "$HASHES_FINAL" -ne "$USUARIOS_ESPERADOS" ]; then
  echo "[init] ERROR: carga incompleta (tablas=$HAY_FINAL/$TABLAS_ESPERADAS," >&2
  echo "[init]        áreas=$FILAS_FINAL/$CATALOGO_ESPERADO, SPs=$SP_FINAL/$SP_TOTAL_ESPERADOS," >&2
  echo "[init]        trigger=$TRG_FINAL/$TRIGGER_ESPERADO, rutas=$RUTAS_FINAL/$RUTAS_ESPERADAS," >&2
  echo "[init]        usuarios=$USUARIOS_FINAL/$USUARIOS_ESPERADOS, rutarol=$RUTAROL_FINAL/$RUTAROL_ESPERADAS," >&2
  echo "[init]        hashes=$HASHES_FINAL/$USUARIOS_ESPERADOS)." >&2
  exit 1
fi

echo "[init] Listo: $HAY_FINAL tablas, $FILAS_FINAL áreas, $SP_FINAL procedimientos,"\
"trigger=$TRG_FINAL, rutas=$RUTAS_FINAL, usuarios=$USUARIOS_FINAL, rutarol=$RUTAROL_FINAL."
