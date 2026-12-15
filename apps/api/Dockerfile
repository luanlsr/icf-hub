FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY NuGet.Config ./
COPY apps/api/src/IcfHub.Domain/IcfHub.Domain.csproj apps/api/src/IcfHub.Domain/
COPY apps/api/src/IcfHub.Application/IcfHub.Application.csproj apps/api/src/IcfHub.Application/
COPY apps/api/src/IcfHub.Infrastructure/IcfHub.Infrastructure.csproj apps/api/src/IcfHub.Infrastructure/
COPY apps/api/src/IcfHub.Api/IcfHub.Api.csproj apps/api/src/IcfHub.Api/
RUN dotnet restore apps/api/src/IcfHub.Api/IcfHub.Api.csproj --configfile NuGet.Config -p:IncludeEfDesignTime=false
COPY apps/api/src/ apps/api/src/
COPY infra/database/rls/ infra/database/rls/
RUN dotnet publish apps/api/src/IcfHub.Api/IcfHub.Api.csproj -c Release --no-restore -o /app/publish /p:UseAppHost=false /p:IncludeEfDesignTime=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=build /app/publish ./
USER $APP_UID
ENTRYPOINT ["dotnet", "IcfHub.Api.dll"]
