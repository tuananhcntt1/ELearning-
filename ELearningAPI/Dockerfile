# ----------- Base Runtime Image -----------
FROM mcr.microsoft.com/dotnet/aspnet:9.0-alpine AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Install EF Core tools for migrations
RUN apk add --no-cache icu-libs
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false

# ----------- Build Image -----------
FROM mcr.microsoft.com/dotnet/sdk:9.0-alpine AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Install EF Core tools
RUN dotnet tool install --global dotnet-ef --version 9.0.0
ENV PATH="$PATH:/root/.dotnet/tools"

# Copy only project files and Directory.Packages.props first for better layer caching
COPY ["Directory.Packages.props", "./"]
COPY ["src/ELearningAPI.WebAPI/ELearningAPI.WebAPI.csproj", "ELearningAPI.WebAPI/"]
COPY ["src/ELearningAPI.Application/ELearningAPI.Application.csproj", "ELearningAPI.Application/"]
COPY ["src/ELearningAPI.Domain/ELearningAPI.Domain.csproj", "ELearningAPI.Domain/"]
COPY ["src/ELearningAPI.Infrastructure/ELearningAPI.Infrastructure.csproj", "ELearningAPI.Infrastructure/"]

# Restore dependencies (this layer will be cached if project files don't change)
RUN dotnet restore "ELearningAPI.WebAPI/ELearningAPI.WebAPI.csproj" \
    --verbosity normal

# Copy source code
COPY src/ .

# Build and publish in one step to reduce layers
WORKDIR "/src/ELearningAPI.WebAPI"
RUN dotnet publish "ELearningAPI.WebAPI.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    --verbosity normal \
    /p:TreatWarningsAsErrors=false

# ----------- Final Runtime Image -----------
FROM base AS final
WORKDIR /app

# Copy published application
COPY --from=build /app/publish .
# Copy SeedData
COPY --from=build /src/ELearningAPI.Infrastructure/Data/SeedData ./../ELearningAPI.Infrastructure/Data/SeedData

ENTRYPOINT ["dotnet", "ELearningAPI.WebAPI.dll"]