# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia el archivo csproj y restaura dependencias
COPY *.csproj ./
RUN dotnet restore

# Copia todo el código y publica en modo Release
COPY . ./
RUN dotnet publish -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./

# Expone el puerto 80, ajusta si tu app usa otro puerto
EXPOSE 80

# Comando para iniciar la app
ENTRYPOINT ["dotnet", "asiastencias-api.dll"]
