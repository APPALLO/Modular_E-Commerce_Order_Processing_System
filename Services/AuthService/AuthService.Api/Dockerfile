FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Services/AuthService/AuthService.Api/AuthService.Api.csproj Services/AuthService/AuthService.Api/
COPY Services/AuthService/AuthService.Application/AuthService.Application.csproj Services/AuthService/AuthService.Application/
COPY Services/AuthService/AuthService.Infrastructure/AuthService.Infrastructure.csproj Services/AuthService/AuthService.Infrastructure/
COPY Services/AuthService/AuthService.Domain/AuthService.Domain.csproj Services/AuthService/AuthService.Domain/
COPY BuildingBlocks/SharedKernel/SharedKernel/SharedKernel.csproj BuildingBlocks/SharedKernel/SharedKernel/
COPY BuildingBlocks/Contracts/Contracts/Contracts.csproj BuildingBlocks/Contracts/Contracts/

RUN dotnet restore Services/AuthService/AuthService.Api/AuthService.Api.csproj

COPY . .
RUN dotnet publish Services/AuthService/AuthService.Api/AuthService.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet","AuthService.Api.dll"]
