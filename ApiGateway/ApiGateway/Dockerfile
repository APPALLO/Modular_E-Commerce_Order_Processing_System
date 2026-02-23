FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ApiGateway/ApiGateway/ApiGateway.csproj ApiGateway/ApiGateway/
COPY BuildingBlocks/SharedKernel/SharedKernel/SharedKernel.csproj BuildingBlocks/SharedKernel/SharedKernel/
COPY BuildingBlocks/Contracts/Contracts/Contracts.csproj BuildingBlocks/Contracts/Contracts/

RUN dotnet restore ApiGateway/ApiGateway/ApiGateway.csproj

COPY . .
RUN dotnet publish ApiGateway/ApiGateway/ApiGateway.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet","ApiGateway.dll"]
