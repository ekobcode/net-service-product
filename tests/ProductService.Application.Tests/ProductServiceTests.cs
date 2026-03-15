using Microsoft.Extensions.Logging.Abstractions;
using ProductService.Application.Interfaces;
using ProductService.Application.Services;
using ProductService.Domain.Entities;

namespace ProductService.Application.Tests;

public class ProductServiceTests
{
    [Fact]
    public async Task GetProducts_ShouldReturnAllProductsFromRepository()
    {
        var expectedProducts = new[]
        {
            new Product { Name = "Mouse", Price = 150000, Stock = 5 },
            new Product { Name = "Keyboard", Price = 300000, Stock = 3 }
        };
        var repository = new FakeProductRepository
        {
            Products = expectedProducts
        };
        var service = new ProductService.Application.Services.ProductService(repository, NullLogger<ProductService.Application.Services.ProductService>.Instance);

        var result = await service.GetProducts();

        Assert.Equal(expectedProducts, result);
    }

    [Fact]
    public async Task GetProduct_ShouldReturnProductFromRepository()
    {
        var productId = Guid.NewGuid();
        var expectedProduct = new Product
        {
            Id = productId,
            Name = "Monitor",
            Description = "27 inch",
            Price = 2500000,
            Stock = 2
        };
        var repository = new FakeProductRepository
        {
            ProductById = expectedProduct
        };
        var service = new ProductService.Application.Services.ProductService(repository, NullLogger<ProductService.Application.Services.ProductService>.Instance);

        var result = await service.GetProduct(productId);

        Assert.Same(expectedProduct, result);
    }

    [Fact]
    public async Task CreateProduct_ShouldAssignIdAndCreatedAtBeforeSaving()
    {
        var product = new Product
        {
            Name = "Laptop",
            Description = "For work",
            Price = 12000000,
            Stock = 4
        };
        var repository = new FakeProductRepository();
        var service = new ProductService.Application.Services.ProductService(repository, NullLogger<ProductService.Application.Services.ProductService>.Instance);

        await service.CreateProduct(product);

        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.True(product.CreatedAt <= DateTime.UtcNow);
        Assert.Same(product, repository.CreatedProduct);
    }

    [Fact]
    public async Task UpdateProduct_ShouldPassProductToRepository()
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Desk",
            Description = "Wooden desk",
            Price = 800000,
            Stock = 1
        };
        var repository = new FakeProductRepository();
        var service = new ProductService.Application.Services.ProductService(repository, NullLogger<ProductService.Application.Services.ProductService>.Instance);

        await service.UpdateProduct(product);

        Assert.Same(product, repository.UpdatedProduct);
    }

    [Fact]
    public async Task DeleteProduct_ShouldPassIdToRepository()
    {
        var productId = Guid.NewGuid();
        var repository = new FakeProductRepository();
        var service = new ProductService.Application.Services.ProductService(repository, NullLogger<ProductService.Application.Services.ProductService>.Instance);

        await service.DeleteProduct(productId);

        Assert.Equal(productId, repository.DeletedProductId);
    }

    private sealed class FakeProductRepository : IProductRepository
    {
        public IEnumerable<Product> Products { get; set; } = Array.Empty<Product>();

        public Product? ProductById { get; set; }

        public Product? CreatedProduct { get; private set; }

        public Product? UpdatedProduct { get; private set; }

        public Guid? DeletedProductId { get; private set; }

        public Task<IEnumerable<Product>> GetAllAsync()
        {
            return Task.FromResult(Products);
        }

        public Task<Product?> GetByIdAsync(Guid id)
        {
            return Task.FromResult(ProductById);
        }

        public Task CreateAsync(Product product)
        {
            CreatedProduct = product;
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Product product)
        {
            UpdatedProduct = product;
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Guid id)
        {
            DeletedProductId = id;
            return Task.CompletedTask;
        }
    }
}
