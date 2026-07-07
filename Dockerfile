FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
ARG GITHUB_TOKEN
WORKDIR /src

COPY nuget.config ./
COPY src/JobsService.Domain/JobsService.Domain.csproj src/JobsService.Domain/
COPY src/JobsService.Core/JobsService.Core.csproj src/JobsService.Core/
COPY src/JobsService.Infrastructure/JobsService.Infrastructure.csproj src/JobsService.Infrastructure/
COPY src/JobsService.API/JobsService.API.csproj src/JobsService.API/
RUN dotnet restore src/JobsService.API/JobsService.API.csproj

COPY src/ src/
WORKDIR /src/src/JobsService.API
RUN dotnet build JobsService.API.csproj -c $BUILD_CONFIGURATION -o /app/build --no-restore

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish JobsService.API.csproj -c $BUILD_CONFIGURATION -o /app/publish --no-restore /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "JobsService.API.dll"]
