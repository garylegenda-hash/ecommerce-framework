using Framework.Models;

namespace Framework.Services;

public class ProductService : IProductService
{
    private readonly List<Product> _products;
    private readonly List<Category> _categories;

    public ProductService()
    {
        _categories = new List<Category>
        {
            new Category { Name = "mens", DisplayName = "Hombres" },
            new Category { Name = "womens", DisplayName = "Mujeres" },
            new Category { Name = "objects", DisplayName = "Objetos" }
        };

        _products = new List<Product>
        {
            new Product { Id = 1, Name = "Camiseta Esencial Hombre (Burdeos)", Price = 120000m, Category = "mens", Color = "Burdeos", ImageUrl = "/images/productos/tee-burdeos.png" },
            new Product { Id = 2, Name = "Camiseta Esencial Hombre (Verde Bosque)", Price = 120000m, Category = "mens", Color = "Verde Bosque", ImageUrl = "/images/productos/tee-verde-bosque.png" },
            new Product { Id = 3, Name = "Camiseta Esencial Hombre (Hueso)", Price = 120000m, Category = "mens", Color = "Hueso", ImageUrl = "/images/productos/tee-hueso.png" },
            new Product { Id = 4, Name = "Camiseta Esencial Hombre (Carbón)", Price = 120000m, Category = "mens", Color = "Carbón", ImageUrl = "/images/productos/tee-carbon.png" },
            new Product { Id = 5, Name = "Camiseta Esencial Hombre (Índigo Lavado)", Price = 120000m, Category = "mens", Color = "Índigo Lavado", ImageUrl = "/images/productos/tee-indigo.png" },
            new Product { Id = 6, Name = "Camiseta Esencial Hombre (Negro)", Price = 120000m, Category = "mens", Color = "Negro", ImageUrl = "/images/productos/tee-negro.png" },
            new Product { Id = 7, Name = "Camiseta Esencial Hombre (Oliva)", Price = 120000m, Category = "mens", Color = "Oliva", ImageUrl = "/images/productos/tee-oliva.png" },
            new Product { Id = 8, Name = "Camiseta Esencial Hombre (Gris Jaspeado)", Price = 120000m, Category = "mens", Color = "Gris Jaspeado", ImageUrl = "/images/productos/tee-gris.png" },
            new Product { Id = 9, Name = "Camiseta Esencial Mujer (Burdeos)", Price = 120000m, Category = "womens", Color = "Burdeos", ImageUrl = "/images/productos/tee-mujer-burdeos.png" },
            new Product { Id = 10, Name = "Camiseta Esencial Mujer (Verde Bosque)", Price = 120000m, Category = "womens", Color = "Verde Bosque", ImageUrl = "/images/productos/tee-mujer-verde.png" },
            new Product { Id = 11, Name = "Camiseta Esencial Mujer (Hueso)", Price = 120000m, Category = "womens", Color = "Hueso", ImageUrl = "/images/productos/tee-mujer-hueso.png" },
            new Product { Id = 12, Name = "Camiseta Esencial Mujer (Negro)", Price = 120000m, Category = "womens", Color = "Negro", ImageUrl = "/images/productos/tee-mujer-negro.png" },
            new Product { Id = 13, Name = "Taza Minimalista", Price = 72000m, Category = "objects", Color = "Blanco", ImageUrl = "/images/productos/taza-blanca.png" },
            new Product { Id = 14, Name = "Organizador de Escritorio", Price = 180000m, Category = "objects", Color = "Natural", ImageUrl = "/images/productos/organizador.png" },
            new Product { Id = 15, Name = "Set de Cuadernos", Price = 100000m, Category = "objects", Color = "Crema", ImageUrl = "/images/productos/cuadernos.png" },
            new Product { Id = 16, Name = "Porta Lápices", Price = 88000m, Category = "objects", Color = "Terracota", ImageUrl = "/images/productos/porta-lapices.png" }
        };
    }

    public IEnumerable<Product> GetAllProducts()
    {
        return _products;
    }

    public IEnumerable<Product> GetProductsByCategory(string category)
    {
        if (string.IsNullOrWhiteSpace(category))
            return _products;

        return _products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
    }

    public IEnumerable<Product> FilterProducts(string? category, string? searchTerm)
    {
        var filtered = _products.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(category))
        {
            filtered = filtered.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            filtered = filtered.Where(p => 
                p.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                p.Color.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
        }

        return filtered;
    }

    public IEnumerable<Category> GetCategories()
    {
        return _categories;
    }
}

