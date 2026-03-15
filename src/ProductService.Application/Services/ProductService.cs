using ProductService.Domain.Entities;
using ProductService.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace ProductService.Application.Services;

public class ProductService
{
    private readonly ILogger<ProductService> _logger;
    private readonly IProductRepository _repo;

    public ProductService(
        IProductRepository repo,
        ILogger<ProductService> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<IEnumerable<Product>> GetProducts()
    {
        _logger.LogInformation(
            "Executing application use case. {Operation} {Layer}",
            "product.list",
            "application");
        return await _repo.GetAllAsync();
    }

    public async Task<Product?> GetProduct(Guid id)
    {
        _logger.LogInformation(
            "Executing application use case. {Operation} {Layer} {ProductId}",
            "product.get",
            "application",
            id);
        return await _repo.GetByIdAsync(id);
    }

    public async Task CreateProduct(Product product)
    {
        product.Id = Guid.NewGuid();
        product.CreatedAt = DateTime.UtcNow;
        _logger.LogInformation(
            "Executing application use case. {Operation} {Layer} {ProductId}",
            "product.create",
            "application",
            product.Id);

        await _repo.CreateAsync(product);
    }

    public async Task UpdateProduct(Product product)
    {
        _logger.LogInformation(
            "Executing application use case. {Operation} {Layer} {ProductId}",
            "product.update",
            "application",
            product.Id);
        await _repo.UpdateAsync(product);
    }

    public async Task DeleteProduct(Guid id)
    {
        _logger.LogInformation(
            "Executing application use case. {Operation} {Layer} {ProductId}",
            "product.delete",
            "application",
            id);
        await _repo.DeleteAsync(id);
    }
}
