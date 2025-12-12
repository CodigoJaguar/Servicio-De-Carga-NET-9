# Dockerfile para ServicioDeCarga - Aplicación de carga de archivos CSV a SQL Server

# Imagen base para runtime (usar Linux para mejor compatibilidad)
FROM mcr.microsoft.com/dotnet/runtime:9.0 AS base
WORKDIR /app

# Crear directorio para archivos de carga
RUN mkdir -p /app/data

# Instalar herramientas para diagnóstico (opcional)
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Imagen para compilación
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["ServicioDeCarga/ServicioDeCarga.csproj", "ServicioDeCarga/"]
RUN dotnet restore "./ServicioDeCarga/ServicioDeCarga.csproj"
COPY . .
WORKDIR "/src/ServicioDeCarga"
RUN dotnet build "./ServicioDeCarga.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Fase de publicación
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ServicioDeCarga.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Imagen final
FROM base AS final
WORKDIR /app

# Copiar la aplicación compilada
COPY --from=publish /app/publish .

# Crear usuario no-root para seguridad
RUN groupadd -r appuser && useradd -r -g appuser appuser
RUN chown -R appuser:appuser /app
USER appuser

# Variables de entorno
ENV DOTNET_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=
ENV CARGA_DIRECTORY=/app/data

# Volumen para archivos de carga
VOLUME ["/app/data"]

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=5s --retries=3 \
    CMD curl -f http://localhost/health || exit 1

# Punto de entrada
ENTRYPOINT ["dotnet", "ServicioDeCarga.dll"]