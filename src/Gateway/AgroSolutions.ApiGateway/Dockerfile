FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/BuildingBlocks/AgroSolutions.Observability/AgroSolutions.Observability.csproj src/BuildingBlocks/AgroSolutions.Observability/
COPY src/Gateway/AgroSolutions.ApiGateway/AgroSolutions.ApiGateway.csproj src/Gateway/AgroSolutions.ApiGateway/

RUN dotnet restore src/Gateway/AgroSolutions.ApiGateway/AgroSolutions.ApiGateway.csproj

COPY src/BuildingBlocks/AgroSolutions.Observability/ src/BuildingBlocks/AgroSolutions.Observability/
COPY src/Gateway/ src/Gateway/

RUN dotnet publish src/Gateway/AgroSolutions.ApiGateway/AgroSolutions.ApiGateway.csproj -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "AgroSolutions.ApiGateway.dll"]
