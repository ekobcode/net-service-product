# ProductService

Simple ASP.NET Core Web API for managing products using a Clean Architecture approach.

## Tech Stack

- .NET 8
- ASP.NET Core Web API
- Dapper
- PostgreSQL
- xUnit
- Docker

## Project Structure

```text
ProductService.sln
src/
  ProductService.API/
    Controllers/
    HealthChecks/
    Program.cs
    ProductService.API.csproj
  ProductService.Application/
    Interfaces/
    Services/
    ProductService.Application.csproj
  ProductService.Domain/
    Entities/
    ProductService.Domain.csproj
  ProductService.Infrastructure/
    Repositories/
    ProductService.Infrastructure.csproj
tests/
  ProductService.Application.Tests/
Dockerfile
docker-compose.yml
```

## Architecture Overview

This project is split into 4 layers:

- `ProductService.Domain`
  Contains the core application entity, such as `Product`.
- `ProductService.Application`
  Contains business logic and abstractions, such as `IProductRepository` and `ProductService`.
- `ProductService.Infrastructure`
  Contains the PostgreSQL data access implementation using Dapper.
- `ProductService.API`
  Contains controllers, health checks, dependency injection, and application startup.

Request flow:

1. The request enters a controller in the API layer.
2. The controller calls a service in the Application layer.
3. The service uses a repository interface instead of a direct implementation.
4. The actual repository implementation lives in the Infrastructure layer.
5. Core entities remain in the Domain layer.

## Features

- CRUD product
- Health check endpoint
- Docker support
- Unit tests for the application layer

## API Endpoints

### Health Check

- `GET /health`

### Products

- `GET /api/products`
- `GET /api/products/{id}`
- `POST /api/products`
- `PUT /api/products/{id}`
- `DELETE /api/products/{id}`

## Example Request Body

For `POST /api/products` or `PUT /api/products/{id}`:

```json
{
  "name": "ASUS Laptop",
  "description": "Laptop for development work",
  "price": 15000000,
  "stock": 10
}
```

## Running Locally

Make sure .NET 8 SDK is installed.

```bash
dotnet restore ProductService.sln
dotnet build ProductService.sln
dotnet run --project src/ProductService.API/ProductService.API.csproj
```

The default development URL usually follows `launchSettings.json`. If you want to set it explicitly:

```bash
dotnet run --project src/ProductService.API/ProductService.API.csproj --urls http://localhost:8080
```

## Database Configuration

The connection string is read from the `ConnectionStrings:Postgres` key.

Example format:

```text
Host=localhost;Port=5432;Database=productdb;Username=postgres;Password=postgres
```

Configuration files:

- `src/ProductService.API/appsettings.json`
- `src/ProductService.API/appsettings.Development.json`

## Running With Docker

Build the API image:

```bash
docker build -t product-service .
```

Run with compose:

```bash
docker compose up --build
```

Notes:

- The current `docker-compose.yml` only runs the API service.
- The API uses a PostgreSQL instance that is assumed to already exist on the external Docker network `local_network`.
- The container connection string is provided through the `ConnectionStrings__Postgres` environment variable in `docker-compose.yml`.

## Running Tests

```bash
dotnet test ProductService.sln
```

The current tests focus on the application layer:

- returning all products
- returning a product by id
- assigning `Id` and `CreatedAt` during product creation
- passing updated product data to the repository
- passing the product id to the repository for deletion

## Postman Collection

The Postman collection is available at:

- `ProductService.postman_collection.json`

Import that file into Postman and update the `baseUrl` variable if needed.

## Notes

- The health check endpoint is available at `/health`.
- Swagger is enabled when the environment is `Development`.
- The repository uses Dapper with direct SQL queries against the `products` table.
