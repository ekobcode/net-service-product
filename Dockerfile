FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ProductService.sln ./
COPY src/ProductService.API/ProductService.API.csproj src/ProductService.API/
COPY src/ProductService.Application/ProductService.Application.csproj src/ProductService.Application/
COPY src/ProductService.Domain/ProductService.Domain.csproj src/ProductService.Domain/
COPY src/ProductService.Infrastructure/ProductService.Infrastructure.csproj src/ProductService.Infrastructure/

RUN dotnet restore src/ProductService.API/ProductService.API.csproj

COPY . ./
RUN dotnet publish src/ProductService.API/ProductService.API.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish ./
ENTRYPOINT ["dotnet", "ProductService.API.dll"]
