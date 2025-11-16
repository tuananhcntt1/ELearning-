# ----------- Base Runtime Image -----------
FROM mcr.microsoft.com/dotnet/aspnet:9.0-alpine AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# ----------- Build Image -----------
FROM mcr.microsoft.com/dotnet/sdk:9.0-alpine AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy only project files for better layer caching
COPY ["src/WebApp/WebApp.csproj", "WebApp/"]

# Restore dependencies (this layer will be cached if project files don't change)
RUN dotnet restore "WebApp/WebApp.csproj" \
    --verbosity normal

# Copy source code
COPY src/ .

# Build and publish in one step to reduce layers
WORKDIR "/src/WebApp"
RUN dotnet publish "WebApp.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    --verbosity normal \
    /p:TreatWarningsAsErrors=false

# ----------- Final Runtime Image -----------
FROM base AS final
WORKDIR /app

# Copy published application
COPY --from=build /app/publish .

# Copy Docker-specific configuration
#COPY src/WebApp/appsettings.Docker.json ./appsettings.Production.json

ENTRYPOINT ["dotnet", "WebApp.dll"]