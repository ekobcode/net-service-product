using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using ProductService.Application.Interfaces;
using ProductService.Domain.Entities;

namespace ProductService.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly string _conn;

    public ProductRepository(IConfiguration config)
    {
        _conn = config.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("The 'Postgres' connection string is not configured.");
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        using var conn = new NpgsqlConnection(_conn);

        return await conn.QueryAsync<Product>(
            "SELECT * FROM products"
        );
    }

    public async Task<Product?> GetByIdAsync(Guid id)
    {
        using var conn = new NpgsqlConnection(_conn);

        return await conn.QueryFirstOrDefaultAsync<Product>(
            "SELECT * FROM products WHERE id=@id",
            new { id }
        );
    }

    public async Task CreateAsync(Product product)
    {
        using var conn = new NpgsqlConnection(_conn);

        await conn.ExecuteAsync(
            @"INSERT INTO products(id,name,description,price,stock,created_at)
              VALUES(@Id,@Name,@Description,@Price,@Stock,@CreatedAt)",
            product
        );
    }

    public async Task UpdateAsync(Product product)
    {
        using var conn = new NpgsqlConnection(_conn);

        await conn.ExecuteAsync(
            @"UPDATE products
              SET name=@Name,
                  description=@Description,
                  price=@Price,
                  stock=@Stock
              WHERE id=@Id",
            product
        );
    }

    public async Task DeleteAsync(Guid id)
    {
        using var conn = new NpgsqlConnection(_conn);

        await conn.ExecuteAsync(
            "DELETE FROM products WHERE id=@id",
            new { id }
        );
    }
}
