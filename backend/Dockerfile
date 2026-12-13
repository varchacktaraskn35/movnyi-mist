FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
# global.json фіксує мажорну версію SDK, packages.lock.json — точні версії пакетів
COPY global.json Directory.Build.props ./
COPY MovnyiMist.Api/MovnyiMist.Api.csproj MovnyiMist.Api/packages.lock.json MovnyiMist.Api/
RUN dotnet restore MovnyiMist.Api/MovnyiMist.Api.csproj --locked-mode
COPY .editorconfig ./
COPY MovnyiMist.Api/ MovnyiMist.Api/
RUN dotnet publish MovnyiMist.Api/MovnyiMist.Api.csproj -c Release -o /app/publish /p:UseAppHost=false --no-restore

# chiseled-образ: без shell і менеджера пакетів, мінімум системних бібліотек (Trivy: 25 -> 1 High)
FROM mcr.microsoft.com/dotnet/aspnet:8.0-noble-chiseled-extra AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production
# Не запускаємо застосунок від root
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "MovnyiMist.Api.dll"]
