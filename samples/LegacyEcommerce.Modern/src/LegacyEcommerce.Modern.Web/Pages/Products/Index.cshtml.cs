using LegacyEcommerce.Modern.Web.Domain.Entities;
using LegacyEcommerce.Modern.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LegacyEcommerce.Modern.Web.Pages.Products;

public class IndexModel : PageModel
{
    private readonly IProductService _productService;
    private readonly ILogger<IndexModel> _logger;

    public IList<Product> Products { get; set; } = new List<Product>();
    public IList<Category> Categories { get; set; } = new List<Category>();

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? CategoryId { get; set; }

    public IndexModel(IProductService productService, ILogger<IndexModel> logger)
    {
        _productService = productService;
        _logger = logger;
    }

    public async Task OnGetAsync()
    {
        Categories = (await _productService.GetCategoriesAsync()).ToList();

        if (!string.IsNullOrWhiteSpace(SearchTerm))
        {
            Products = (await _productService.SearchProductsAsync(SearchTerm)).ToList();
        }
        else if (CategoryId.HasValue)
        {
            Products = (await _productService.GetProductsByCategoryAsync(CategoryId.Value)).ToList();
        }
        else
        {
            Products = (await _productService.GetAllProductsAsync()).ToList();
        }

        _logger.LogInformation("Products page loaded with {Count} products", Products.Count);
    }
}
