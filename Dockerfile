# Etapa de compilación
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar archivos de proyecto y restaurar dependencias
COPY ["MillionBackend/MillionBackend.csproj", "MillionBackend/"]
RUN dotnet restore "MillionBackend/MillionBackend.csproj"

# Copiar todo el código fuente
COPY . .

# Compilar la aplicación
WORKDIR "/src/MillionBackend"
RUN dotnet build "MillionBackend.csproj" -c Release -o /app/build

# Publicar la aplicación
FROM build AS publish
RUN dotnet publish "MillionBackend.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa final - imagen de runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Exponer el puerto 5000
EXPOSE 5000

# Copiar los archivos publicados
COPY --from=publish /app/publish .

# Configurar el punto de entrada
ENTRYPOINT ["dotnet", "MillionBackend.dll"]

