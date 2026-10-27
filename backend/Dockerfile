FROM mcr.microsoft.com/dotnet/sdk:10.0

WORKDIR /app/GestionProfesoral.Api

COPY GestionProfesoral.Api/GestionProfesoral.Api.csproj ./
RUN dotnet restore

COPY GestionProfesoral.Api/ ./

EXPOSE 8080

CMD ["dotnet", "watch", "run", "--no-launch-profile", "--urls", "http://+:8080"]
