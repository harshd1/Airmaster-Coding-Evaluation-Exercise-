using Airmaster.OrderManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Airmaster.OrderManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductCatalogService _catalog;

    public ProductsController(IProductCatalogService catalog)
    {
        _catalog = catalog;
    }

    [HttpGet]
    public IActionResult GetProducts() => Ok(_catalog.GetProducts());

    [HttpGet("{id}")]
    public IActionResult GetProduct(Guid id)
    {
        var product = _catalog.GetProduct(id);
        return product is not null ? Ok(product) : NotFound();
    }
}
