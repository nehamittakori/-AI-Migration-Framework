using LegacyEcommerce.Modern.Web.Domain.Entities;
using LegacyEcommerce.Modern.Web.Extensions;
using LegacyEcommerce.Modern.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LegacyEcommerce.Modern.Web.Pages.Products;

public class DetailsModel : PageModel
{
    private readonly IProductService _productService;
    private readonly ICartService _cartService;
    private readonly ILogger<DetailsModel> _logger;

    public Product? Product { get; set; }

    public DetailsModel(IProductService productService, ICartService cartService, ILogger<DetailsModel> logger)
    {
        _productService = productService;
        _cartService = cartService;
        _logger = logger;
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Product = await _productService.GetProductByIdAsync(id);
        if (Product == null)
        {
            return Page();
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, int quantity = 1)
    {
        if (!User.Identity?.IsAuthenticated ?? true)
        {
            return RedirectToPage("/Account/Login");
        }

        var product = await _productService.GetProductByIdAsync(id);
        if (product == null)
        {
            TempData["ErrorMessage"] = "Product not found.";
            return RedirectToPage("/Products/Index");
        }

        var cartItems = HttpContext.Session.GetCart();
        cartItems = _cartService.AddToCart(cartItems, product, quantity);
        HttpContext.Session.SetCart(cartItems);

        TempData["SuccessMessage"] = $"{product.Name} added to cart.";
        _logger.LogInformation("Added {Quantity}x {ProductName} to cart", quantity, product.Name);
        return RedirectToPage("/Cart/Index");
    }
}
