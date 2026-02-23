FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Services/PaymentService/PaymentService.Api/PaymentService.Api.csproj Services/PaymentService/PaymentService.Api/
COPY Services/PaymentService/PaymentService.Application/PaymentService.Application.csproj Services/PaymentService/PaymentService.Application/
COPY Services/PaymentService/PaymentService.Infrastructure/PaymentService.Infrastructure.csproj Services/PaymentService/PaymentService.Infrastructure/
COPY Services/PaymentService/PaymentService.Domain/PaymentService.Domain.csproj Services/PaymentService/PaymentService.Domain/
COPY BuildingBlocks/SharedKernel/SharedKernel/SharedKernel.csproj BuildingBlocks/SharedKernel/SharedKernel/
COPY BuildingBlocks/Contracts/Contracts/Contracts.csproj BuildingBlocks/Contracts/Contracts/

RUN dotnet restore Services/PaymentService/PaymentService.Api/PaymentService.Api.csproj

COPY . .
RUN dotnet publish Services/PaymentService/PaymentService.Api/PaymentService.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet","PaymentService.Api.dll"]
