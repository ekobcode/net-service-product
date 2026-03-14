using ProductService.Domain.Entities;
using ProductService.Application.Interfaces;

namespace ProductService.Application.Services;

public class ProductService
{
    private readonly IProductRepository _repo;

    public ProductService(IProductRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<Product>> GetProducts()
    {
        return await _repo.GetAllAsync();
    }

    public async Task<Product?> GetProduct(Guid id)
    {
        return await _repo.GetByIdAsync(id);
    }

    public async Task CreateProduct(Product product)
    {
        product.Id = Guid.NewGuid();
        product.CreatedAt = DateTime.UtcNow;

        await _repo.CreateAsync(product);
    }

    public async Task UpdateProduct(Product product)
    {
        await _repo.UpdateAsync(product);
    }

    public async Task DeleteProduct(Guid id)
    {
        await _repo.DeleteAsync(id);
    }
}