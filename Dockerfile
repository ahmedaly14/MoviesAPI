# Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restore first, so source changes don't invalidate the package layer
COPY MoviesAPI.sln ./
COPY src/MoviesAPI.Domain/MoviesAPI.Domain.csproj src/MoviesAPI.Domain/
COPY src/MoviesAPI.Application/MoviesAPI.Application.csproj src/MoviesAPI.Application/
COPY src/MoviesAPI.Infrastructure/MoviesAPI.Infrastructure.csproj src/MoviesAPI.Infrastructure/
COPY src/MoviesAPI.API/MoviesAPI.API.csproj src/MoviesAPI.API/
COPY tests/MoviesAPI.UnitTests/MoviesAPI.UnitTests.csproj tests/MoviesAPI.UnitTests/
COPY tests/MoviesAPI.IntegrationTests/MoviesAPI.IntegrationTests.csproj tests/MoviesAPI.IntegrationTests/
RUN dotnet restore src/MoviesAPI.API/MoviesAPI.API.csproj

COPY . .
RUN dotnet publish src/MoviesAPI.API/MoviesAPI.API.csproj -c Release -o /app/publish /p:UseAppHost=false

# Run
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=10000
EXPOSE 10000
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MoviesAPI.API.dll"]
