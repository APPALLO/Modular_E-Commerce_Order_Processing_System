FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Services/InventoryService/InventoryService.Api/InventoryService.Api.csproj Services/InventoryService/InventoryService.Api/
COPY Services/InventoryService/InventoryService.Application/InventoryService.Application.csproj Services/InventoryService/InventoryService.Application/
COPY Services/InventoryService/InventoryService.Infrastructure/InventoryService.Infrastructure.csproj Services/InventoryService/InventoryService.Infrastructure/
COPY Services/InventoryService/InventoryService.Domain/InventoryService.Domain.csproj Services/InventoryService/InventoryService.Domain/
COPY BuildingBlocks/SharedKernel/SharedKernel/SharedKernel.csproj BuildingBlocks/SharedKernel/SharedKernel/
COPY BuildingBlocks/Contracts/Contracts/Contracts.csproj BuildingBlocks/Contracts/Contracts/

RUN dotnet restore Services/InventoryService/InventoryService.Api/InventoryService.Api.csproj

COPY . .
RUN dotnet publish Services/InventoryService/InventoryService.Api/InventoryService.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet","InventoryService.Api.dll"]
