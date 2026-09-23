# Dockerfile de la API — modo desarrollo (Artículo 5 de la constitución).
# En runtime ./backend se monta como volumen en /app, así que guardar un
# .cs recompila y reinicia solo (dotnet watch).
FROM mcr.microsoft.com/dotnet/sdk:10.0

WORKDIR /app

# Copiar el proyecto y restaurar dependencias en la imagen (caché de build;
# el volumen montado encima no borra el paquete NuGet del caché global).
COPY . .
RUN dotnet restore

EXPOSE 8080

# Puerto nativo de la API dentro del contenedor (mapeado a 8036 en el host).
# --urls con 0.0.0.0 para que sea accesible desde fuera del contenedor.
ENTRYPOINT ["dotnet", "watch", "run", "--urls", "http://0.0.0.0:8080"]