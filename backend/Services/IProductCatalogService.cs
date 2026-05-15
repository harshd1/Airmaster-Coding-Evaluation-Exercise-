using Airmaster.OrderManagement.Api.Models;

namespace Airmaster.OrderManagement.Api.Services;

public interface IProductCatalogService
{
    IEnumerable<Product> GetProducts();
    Product? GetProduct(Guid productId);
}
