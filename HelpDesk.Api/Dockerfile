# IHD-59: container image for HelpDesk.Api.
# Build from the repository root:  docker build -f HelpDesk.Api/Dockerfile -t helpdesk-api:local .

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restore first, so this layer is cached when only code changes.
COPY global.json ./
COPY HelpDesk.Core/HelpDesk.Core.csproj HelpDesk.Core/
COPY HelpDesk.Api/HelpDesk.Api.csproj HelpDesk.Api/
RUN dotnet restore HelpDesk.Api/HelpDesk.Api.csproj

COPY HelpDesk.Core/ HelpDesk.Core/
COPY HelpDesk.Api/ HelpDesk.Api/
RUN dotnet publish HelpDesk.Api/HelpDesk.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# The SQLite database lives in /data (a Docker volume), so tickets survive a restart.
RUN mkdir -p /data && chown "$APP_UID" /data
ENV ConnectionStrings__HelpDesk="Data Source=/data/helpdesk.db"

COPY --from=build /app/publish .

# Run as the non-root user that the .NET image provides.
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "HelpDesk.Api.dll"]
