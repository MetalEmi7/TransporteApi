# 1. Imagen base para compilar
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 2. Copiamos los archivos del proyecto
COPY TransporteApi.csproj .
RUN dotnet restore

# 2,5. Copiamos el resto del código
COPY . .
RUN dotnet publish -c Release -o /app/publish

# 3. Imagen liviana para ejecutar
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .
EXPOSE 8080

ENTRYPOINT ["dotnet", "TransporteApi.dll"]
