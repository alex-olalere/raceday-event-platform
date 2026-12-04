# ---------- 1. Build stage: full .NET SDK ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore first so this layer is cached until the project file changes
COPY ["RaceDay - MVC.csproj", "./"]
RUN dotnet restore "RaceDay - MVC.csproj"

# Copy the rest of the source and publish a Release build
COPY . .
RUN dotnet publish "RaceDay - MVC.csproj" \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

# ---------- 2. Runtime stage: small ASP.NET Core image ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    RaceDayApi__BaseUrl=http://host.docker.internal:5041/ \
    TZ=Africa/Johannesburg

EXPOSE 8080

COPY --from=build /app/publish .

# Run as the non-root user that ships with the .NET images
USER $APP_UID

ENTRYPOINT ["dotnet", "RaceDay.Mvc.dll"]