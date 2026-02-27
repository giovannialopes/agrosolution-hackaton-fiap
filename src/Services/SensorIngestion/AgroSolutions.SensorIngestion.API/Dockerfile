FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5003

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/BuildingBlocks/AgroSolutions.Common/AgroSolutions.Common.csproj src/BuildingBlocks/AgroSolutions.Common/
COPY src/BuildingBlocks/AgroSolutions.MessageBus/AgroSolutions.MessageBus.csproj src/BuildingBlocks/AgroSolutions.MessageBus/
COPY src/BuildingBlocks/AgroSolutions.Observability/AgroSolutions.Observability.csproj src/BuildingBlocks/AgroSolutions.Observability/
COPY src/Services/SensorIngestion/AgroSolutions.SensorIngestion.Domain/AgroSolutions.SensorIngestion.Domain.csproj src/Services/SensorIngestion/AgroSolutions.SensorIngestion.Domain/
COPY src/Services/SensorIngestion/AgroSolutions.SensorIngestion.Application/AgroSolutions.SensorIngestion.Application.csproj src/Services/SensorIngestion/AgroSolutions.SensorIngestion.Application/
COPY src/Services/SensorIngestion/AgroSolutions.SensorIngestion.Infrastructure/AgroSolutions.SensorIngestion.Infrastructure.csproj src/Services/SensorIngestion/AgroSolutions.SensorIngestion.Infrastructure/
COPY src/Services/SensorIngestion/AgroSolutions.SensorIngestion.API/AgroSolutions.SensorIngestion.API.csproj src/Services/SensorIngestion/AgroSolutions.SensorIngestion.API/

RUN dotnet restore src/Services/SensorIngestion/AgroSolutions.SensorIngestion.API/AgroSolutions.SensorIngestion.API.csproj

COPY src/BuildingBlocks/ src/BuildingBlocks/
COPY src/Services/SensorIngestion/ src/Services/SensorIngestion/

RUN dotnet publish src/Services/SensorIngestion/AgroSolutions.SensorIngestion.API/AgroSolutions.SensorIngestion.API.csproj -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:5003
ENTRYPOINT ["dotnet", "AgroSolutions.SensorIngestion.API.dll"]
