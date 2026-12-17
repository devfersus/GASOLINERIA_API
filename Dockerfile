# Imagen para publicar la API de Gasolinería / Almacén (Render u otro servidor con Docker).
# Configuración por variables de entorno (no se copian secretos):
#   ConnectionStrings__DefaultConnection = Host=...;Database=...;Username=...;Password=...;SSL Mode=Require
#   Jwt__Key                             = clave larga y aleatoria (distinta a la local)
#   Cors__AllowedOrigins__0              = https://<tu-frontend>.vercel.app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish src/Host/Almacen.Api/Almacen.Api.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0
RUN apt-get update && apt-get install -y --no-install-recommends tzdata && rm -rf /var/lib/apt/lists/*
ENV TZ=America/Lima \
    ASPNETCORE_HTTP_PORTS=10000 \
    ASPNETCORE_ENVIRONMENT=Production
WORKDIR /app
COPY --from=build /app .
EXPOSE 10000
ENTRYPOINT ["dotnet", "Almacen.Api.dll"]
