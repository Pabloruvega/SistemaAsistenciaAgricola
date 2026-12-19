# Imagen de la API para Railway (y para el perfil "completo" de docker-compose).
# Se construye desde la carpeta backend:  docker build -f src/SAA.Api/Dockerfile .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish src/SAA.Api/SAA.Api.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
# Las imágenes de .NET escuchan en el puerto 8080 por defecto
EXPOSE 8080
ENTRYPOINT ["dotnet", "SAA.Api.dll"]
