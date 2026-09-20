FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY MovnyiMist.Api/MovnyiMist.Api.csproj MovnyiMist.Api/
RUN dotnet restore MovnyiMist.Api/MovnyiMist.Api.csproj
COPY MovnyiMist.Api/ MovnyiMist.Api/
RUN dotnet publish MovnyiMist.Api/MovnyiMist.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "MovnyiMist.Api.dll"]
