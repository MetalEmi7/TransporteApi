# Imagen base para compilar
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiamos los archivos del proyecto
COPY TransporteApi.csproj .
RUN dotnet restore

# Copiamos el resto del código
COPY . .
RUN dotnet publish -c Release -o /app/publish

# Imagen liviana para ejecutar
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .
EXPOSE 8080

ENTRYPOINT ["dotnet", "TransporteApi.dll"]
