using Framework.Services;
using Microsoft.AspNetCore.Mvc;

namespace Framework.Controllers;

public class HomeController : Controller
{
    private readonly IProductService _productService;

    public HomeController(IProductService productService)
    {
        _productService = productService;
    }

    public IActionResult Index(string? category, string? search)
    {
        var products = _productService.FilterProducts(category, search);
        var categories = _productService.GetCategories();
        
        ViewBag.Categories = categories;
        ViewBag.SelectedCategory = category ?? "mens";
        ViewBag.SearchTerm = search;

        return View(products);
    }
}

