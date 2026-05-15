using Airmaster.OrderManagement.Api.Models;

namespace Airmaster.OrderManagement.Api.Services;

public class ProductCatalogService : IProductCatalogService
{
    private readonly List<Product> _products = new()
    {
        new Product { ProductId = Guid.NewGuid(), Name = "Global Smart Speaker", Description = "Voice-enabled speaker for home automation.", Price = 129.99m, Stock = 250, Category = "Electronics" },
        new Product { ProductId = Guid.NewGuid(), Name = "Premium Travel Backpack", Description = "Water-resistant backpack with 30L capacity.", Price = 89.99m, Stock = 150, Category = "Travel" },
        new Product { ProductId = Guid.NewGuid(), Name = "Wireless Headphones", Description = "Noise-cancelling headphones with 30h battery.", Price = 179.99m, Stock = 300, Category = "Audio" }
    };

    public IEnumerable<Product> GetProducts() => _products;

    public Product? GetProduct(Guid productId) => _products.FirstOrDefault(p => p.ProductId == productId);
}
