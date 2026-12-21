FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
# project files first, so the restore layer stays cached until dependencies change
COPY src/InfiniStatus.Core/InfiniStatus.Core.csproj src/InfiniStatus.Core/
COPY src/InfiniStatus.Api/InfiniStatus.Api.csproj src/InfiniStatus.Api/
RUN dotnet restore src/InfiniStatus.Api/InfiniStatus.Api.csproj
COPY src/ src/
RUN dotnet publish src/InfiniStatus.Api/InfiniStatus.Api.csproj -c Release --no-restore -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ARG APP_VERSION=0.0.0-dev
ENV APP_VERSION=$APP_VERSION
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "InfiniStatus.Api.dll"]
