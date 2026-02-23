FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Services/OrderService/OrderService.Api/OrderService.Api.csproj Services/OrderService/OrderService.Api/
COPY Services/OrderService/OrderService.Application/OrderService.Application.csproj Services/OrderService/OrderService.Application/
COPY Services/OrderService/OrderService.Infrastructure/OrderService.Infrastructure.csproj Services/OrderService/OrderService.Infrastructure/
COPY Services/OrderService/OrderService.Domain/OrderService.Domain.csproj Services/OrderService/OrderService.Domain/
COPY BuildingBlocks/SharedKernel/SharedKernel/SharedKernel.csproj BuildingBlocks/SharedKernel/SharedKernel/
COPY BuildingBlocks/Contracts/Contracts/Contracts.csproj BuildingBlocks/Contracts/Contracts/

RUN dotnet restore Services/OrderService/OrderService.Api/OrderService.Api.csproj

COPY . .
RUN dotnet publish Services/OrderService/OrderService.Api/OrderService.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet","OrderService.Api.dll"]
