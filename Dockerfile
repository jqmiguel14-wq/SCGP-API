# ===============================
# BUILD
# ===============================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar todo el proyecto
COPY . .

# Restaurar dependencias (Verifica que sea Solucion con 'c')
RUN dotnet restore "SCGP.Solucion.sln"

# Publicar la API
WORKDIR "/src/SCGP.Api"
RUN dotnet publish "SCGP.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ===============================
# RUNTIME
# ===============================
# CORRECCIÓN: Usar la versión 8.0 para que coincida con tu proyecto
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Librerías necesarias (PostgreSQL / seguridad)
RUN apt-get update && apt-get install -y libgssapi-krb5-2 && rm -rf /var/lib/apt/lists/*

# Copiar la app publicada
COPY --from=build /app/publish .

# Configuración para Render
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Ejecutar la API
ENTRYPOINT ["dotnet", "SCGP.Api.dll"]