using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Npgsql;
using ProductService.Application.Interfaces;
using ProductService.Domain.Entities;
using System.Diagnostics;

namespace ProductService.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly string _conn;
    private readonly ILogger<ProductRepository> _logger;

    public ProductRepository(
        IConfiguration config,
        ILogger<ProductRepository> logger)
    {
        _logger = logger;
        _conn = config.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("The 'Postgres' connection string is not configured.");
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        const string operation = "product.list";
        var stopwatch = Stopwatch.StartNew();
        using var conn = new NpgsqlConnection(_conn);

        var products = (await conn.QueryAsync<Product>(
            "SELECT * FROM products"
        )).ToList();

        stopwatch.Stop();
        _logger.LogInformation(
            "Database query completed. {Operation} {Layer} {DbSystem} {DbOperation} {Table} {DurationMs} {RecordCount}",
            operation,
            "infrastructure",
            "postgresql",
            "select",
            "products",
            stopwatch.Elapsed.TotalMilliseconds,
            products.Count);

        return products;
    }

    public async Task<Product?> GetByIdAsync(Guid id)
    {
        const string operation = "product.get";
        var stopwatch = Stopwatch.StartNew();
        using var conn = new NpgsqlConnection(_conn);

        var product = await conn.QueryFirstOrDefaultAsync<Product>(
            "SELECT * FROM products WHERE id=@id",
            new { id }
        );

        stopwatch.Stop();
        _logger.LogInformation(
            "Database query completed. {Operation} {Layer} {DbSystem} {DbOperation} {Table} {ProductId} {DurationMs} {Found}",
            operation,
            "infrastructure",
            "postgresql",
            "select",
            "products",
            id,
            stopwatch.Elapsed.TotalMilliseconds,
            product is not null);

        return product;
    }

    public async Task CreateAsync(Product product)
    {
        const string operation = "product.create";
        var stopwatch = Stopwatch.StartNew();
        using var conn = new NpgsqlConnection(_conn);

        var affectedRows = await conn.ExecuteAsync(
            @"INSERT INTO products(id,name,description,price,stock,created_at)
              VALUES(@Id,@Name,@Description,@Price,@Stock,@CreatedAt)",
            product
        );

        stopwatch.Stop();
        _logger.LogInformation(
            "Database command completed. {Operation} {Layer} {DbSystem} {DbOperation} {Table} {ProductId} {DurationMs} {AffectedRows}",
            operation,
            "infrastructure",
            "postgresql",
            "insert",
            "products",
            product.Id,
            stopwatch.Elapsed.TotalMilliseconds,
            affectedRows);
    }

    public async Task UpdateAsync(Product product)
    {
        const string operation = "product.update";
        var stopwatch = Stopwatch.StartNew();
        using var conn = new NpgsqlConnection(_conn);

        var affectedRows = await conn.ExecuteAsync(
            @"UPDATE products
              SET name=@Name,
                  description=@Description,
                  price=@Price,
                  stock=@Stock
              WHERE id=@Id",
            product
        );

        stopwatch.Stop();
        _logger.LogInformation(
            "Database command completed. {Operation} {Layer} {DbSystem} {DbOperation} {Table} {ProductId} {DurationMs} {AffectedRows}",
            operation,
            "infrastructure",
            "postgresql",
            "update",
            "products",
            product.Id,
            stopwatch.Elapsed.TotalMilliseconds,
            affectedRows);
    }

    public async Task DeleteAsync(Guid id)
    {
        const string operation = "product.delete";
        var stopwatch = Stopwatch.StartNew();
        using var conn = new NpgsqlConnection(_conn);

        var affectedRows = await conn.ExecuteAsync(
            "DELETE FROM products WHERE id=@id",
            new { id }
        );

        stopwatch.Stop();
        _logger.LogInformation(
            "Database command completed. {Operation} {Layer} {DbSystem} {DbOperation} {Table} {ProductId} {DurationMs} {AffectedRows}",
            operation,
            "infrastructure",
            "postgresql",
            "delete",
            "products",
            id,
            stopwatch.Elapsed.TotalMilliseconds,
            affectedRows);
    }
}
