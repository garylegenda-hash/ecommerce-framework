using Framework.Models;

namespace Framework.Services;

public interface IProductService
{
    IEnumerable<Product> GetAllProducts();
    IEnumerable<Product> GetProductsByCategory(string category);
    IEnumerable<Product> FilterProducts(string? category, string? searchTerm);
    IEnumerable<Category> GetCategories();
}

