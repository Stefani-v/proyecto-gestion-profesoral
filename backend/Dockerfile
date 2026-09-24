# backend/Dockerfile — imagen de la API (Artículo 5)
#
# DISEÑO: la imagen trae el SDK y el restore de las dependencias, pero el
# código fuente entra por VOLUMEN desde el docker-compose (la API corre con
# `dotnet watch`): guardar un .cs recompila y reinicia el contenedor solo.
# Por eso aquí NO se copia el código: solo el .csproj, para dejar listo
# el restore de paquetes en una capa reutilizable.

FROM mcr.microsoft.com/dotnet/sdk:10.0

WORKDIR /app

# 1) Primero el .csproj: si el código cambia pero los paquetes no,
#    esta capa se conserva y el restore no se repite.
#    OJO: el build context del compose es ./backend (la carpeta padre),
#    por eso la ruta incluye la subcarpeta del proyecto.
COPY GestionProfesoral.Api/GestionProfesoral.Api.csproj ./
RUN dotnet restore

# 2) El código llega por volumen (docker-compose.yml → ./backend/GestionProfesoral.Api:/app)

# Puerto nativo de Kestrel dentro del contenedor (afuera se mapea 8036)
EXPOSE 8080

# `dotnet watch run` = recompila y reinicia ante cada cambio (Artículo 5).
# --no-launch-profile: no usamos launchSettings, el entorno lo fija el compose.
CMD ["dotnet", "watch", "run", "--no-launch-profile"]
