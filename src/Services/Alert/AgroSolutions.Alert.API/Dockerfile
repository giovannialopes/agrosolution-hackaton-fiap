FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5004

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/BuildingBlocks/AgroSolutions.Common/AgroSolutions.Common.csproj src/BuildingBlocks/AgroSolutions.Common/
COPY src/BuildingBlocks/AgroSolutions.MessageBus/AgroSolutions.MessageBus.csproj src/BuildingBlocks/AgroSolutions.MessageBus/
COPY src/BuildingBlocks/AgroSolutions.Observability/AgroSolutions.Observability.csproj src/BuildingBlocks/AgroSolutions.Observability/
COPY src/Services/Alert/AgroSolutions.Alert.Domain/AgroSolutions.Alert.Domain.csproj src/Services/Alert/AgroSolutions.Alert.Domain/
COPY src/Services/Alert/AgroSolutions.Alert.Application/AgroSolutions.Alert.Application.csproj src/Services/Alert/AgroSolutions.Alert.Application/
COPY src/Services/Alert/AgroSolutions.Alert.Infrastructure/AgroSolutions.Alert.Infrastructure.csproj src/Services/Alert/AgroSolutions.Alert.Infrastructure/
COPY src/Services/Alert/AgroSolutions.Alert.API/AgroSolutions.Alert.API.csproj src/Services/Alert/AgroSolutions.Alert.API/

RUN dotnet restore src/Services/Alert/AgroSolutions.Alert.API/AgroSolutions.Alert.API.csproj

COPY src/BuildingBlocks/ src/BuildingBlocks/
COPY src/Services/Alert/ src/Services/Alert/

RUN dotnet publish src/Services/Alert/AgroSolutions.Alert.API/AgroSolutions.Alert.API.csproj -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:5004
ENTRYPOINT ["dotnet", "AgroSolutions.Alert.API.dll"]
