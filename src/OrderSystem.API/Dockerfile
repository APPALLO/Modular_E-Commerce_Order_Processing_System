FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/OrderSystem.API/OrderSystem.API.csproj", "src/OrderSystem.API/"]
COPY ["src/OrderSystem.Application/OrderSystem.Application.csproj", "src/OrderSystem.Application/"]
COPY ["src/OrderSystem.Domain/OrderSystem.Domain.csproj", "src/OrderSystem.Domain/"]
COPY ["src/OrderSystem.Infrastructure/OrderSystem.Infrastructure.csproj", "src/OrderSystem.Infrastructure/"]
RUN dotnet restore "src/OrderSystem.API/OrderSystem.API.csproj"
COPY . .
WORKDIR "/src/src/OrderSystem.API"
RUN dotnet build "OrderSystem.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "OrderSystem.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OrderSystem.API.dll"]
