FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5001

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/BuildingBlocks/AgroSolutions.Common/AgroSolutions.Common.csproj src/BuildingBlocks/AgroSolutions.Common/
COPY src/BuildingBlocks/AgroSolutions.MessageBus/AgroSolutions.MessageBus.csproj src/BuildingBlocks/AgroSolutions.MessageBus/
COPY src/BuildingBlocks/AgroSolutions.Observability/AgroSolutions.Observability.csproj src/BuildingBlocks/AgroSolutions.Observability/
COPY src/Services/Identity/AgroSolutions.Identity.Domain/AgroSolutions.Identity.Domain.csproj src/Services/Identity/AgroSolutions.Identity.Domain/
COPY src/Services/Identity/AgroSolutions.Identity.Application/AgroSolutions.Identity.Application.csproj src/Services/Identity/AgroSolutions.Identity.Application/
COPY src/Services/Identity/AgroSolutions.Identity.Infrastructure/AgroSolutions.Identity.Infrastructure.csproj src/Services/Identity/AgroSolutions.Identity.Infrastructure/
COPY src/Services/Identity/AgroSolutions.Identity.API/AgroSolutions.Identity.API.csproj src/Services/Identity/AgroSolutions.Identity.API/

RUN dotnet restore src/Services/Identity/AgroSolutions.Identity.API/AgroSolutions.Identity.API.csproj

COPY src/BuildingBlocks/ src/BuildingBlocks/
COPY src/Services/Identity/ src/Services/Identity/

RUN dotnet publish src/Services/Identity/AgroSolutions.Identity.API/AgroSolutions.Identity.API.csproj -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:5001
ENTRYPOINT ["dotnet", "AgroSolutions.Identity.API.dll"]
