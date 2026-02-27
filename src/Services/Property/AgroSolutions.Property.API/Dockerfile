FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5002

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/BuildingBlocks/AgroSolutions.Common/AgroSolutions.Common.csproj src/BuildingBlocks/AgroSolutions.Common/
COPY src/BuildingBlocks/AgroSolutions.MessageBus/AgroSolutions.MessageBus.csproj src/BuildingBlocks/AgroSolutions.MessageBus/
COPY src/BuildingBlocks/AgroSolutions.Observability/AgroSolutions.Observability.csproj src/BuildingBlocks/AgroSolutions.Observability/
COPY src/Services/Property/AgroSolutions.Property.Domain/AgroSolutions.Property.Domain.csproj src/Services/Property/AgroSolutions.Property.Domain/
COPY src/Services/Property/AgroSolutions.Property.Application/AgroSolutions.Property.Application.csproj src/Services/Property/AgroSolutions.Property.Application/
COPY src/Services/Property/AgroSolutions.Property.Infrastructure/AgroSolutions.Property.Infrastructure.csproj src/Services/Property/AgroSolutions.Property.Infrastructure/
COPY src/Services/Property/AgroSolutions.Property.API/AgroSolutions.Property.API.csproj src/Services/Property/AgroSolutions.Property.API/

RUN dotnet restore src/Services/Property/AgroSolutions.Property.API/AgroSolutions.Property.API.csproj

COPY src/BuildingBlocks/ src/BuildingBlocks/
COPY src/Services/Property/ src/Services/Property/

RUN dotnet publish src/Services/Property/AgroSolutions.Property.API/AgroSolutions.Property.API.csproj -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:5002
ENTRYPOINT ["dotnet", "AgroSolutions.Property.API.dll"]
