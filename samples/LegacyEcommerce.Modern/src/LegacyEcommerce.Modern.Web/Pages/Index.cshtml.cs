using LegacyEcommerce.Modern.Web.Domain.Entities;
using LegacyEcommerce.Modern.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LegacyEcommerce.Modern.Web.Pages;

public class IndexModel : PageModel
{
    private readonly IProductService _productService;
    private readonly ILogger<IndexModel> _logger;

    public IList<Product> FeaturedProducts { get; set; } = new List<Product>();

    public IndexModel(IProductService productService, ILogger<IndexModel> logger)
    {
        _productService = productService;
        _logger = logger;
    }

    public async Task OnGetAsync()
    {
        var allProducts = await _productService.GetAllProductsAsync();
        FeaturedProducts = allProducts.Take(4).ToList();
        _logger.LogInformation("Loaded {Count} featured products", FeaturedProducts.Count);
    }
}
