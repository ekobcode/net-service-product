using Microsoft.AspNetCore.Mvc;
using ProductService.Domain.Entities;
using ProductAppService = ProductService.Application.Services.ProductService;

namespace ProductService.API.Controllers;

[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    private readonly ILogger<ProductController> _logger;
    private readonly ProductAppService _service;

    public ProductController(
        ProductAppService service,
        ILogger<ProductController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation(
            "Handling product list request. {Operation} {Resource}",
            "product.list",
            "product");
        return Ok(await _service.GetProducts());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        _logger.LogInformation(
            "Handling product detail request. {Operation} {Resource} {ProductId}",
            "product.get",
            "product",
            id);
        var product = await _service.GetProduct(id);

        if (product == null)
        {
            _logger.LogWarning(
                "Requested product was not found. {Operation} {Resource} {ProductId}",
                "product.get",
                "product",
                id);
            return NotFound();
        }

        return Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Product product)
    {
        _logger.LogInformation(
            "Handling product create request. {Operation} {Resource} {ProductName}",
            "product.create",
            "product",
            product.Name);
        await _service.CreateProduct(product);

        return Ok(product);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, Product product)
    {
        product.Id = id;
        _logger.LogInformation(
            "Handling product update request. {Operation} {Resource} {ProductId}",
            "product.update",
            "product",
            id);

        await _service.UpdateProduct(product);

        return Ok(product);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        _logger.LogInformation(
            "Handling product delete request. {Operation} {Resource} {ProductId}",
            "product.delete",
            "product",
            id);
        await _service.DeleteProduct(id);

        return Ok();
    }
}
