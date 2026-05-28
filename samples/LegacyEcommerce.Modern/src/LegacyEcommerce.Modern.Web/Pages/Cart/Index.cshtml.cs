using LegacyEcommerce.Modern.Web.Domain.Entities;
using LegacyEcommerce.Modern.Web.Extensions;
using LegacyEcommerce.Modern.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LegacyEcommerce.Modern.Web.Pages.Cart;

public class IndexModel : PageModel
{
    private readonly ICartService _cartService;
    private readonly ILogger<IndexModel> _logger;

    public List<CartItem> CartItems { get; set; } = new();
    public decimal CartTotal { get; set; }

    public IndexModel(ICartService cartService, ILogger<IndexModel> logger)
    {
        _cartService = cartService;
        _logger = logger;
    }

    public void OnGet()
    {
        CartItems = HttpContext.Session.GetCart();
        CartTotal = _cartService.GetCartTotal(CartItems);
    }

    public IActionResult OnPostUpdate(int productId, int quantity)
    {
        var cartItems = HttpContext.Session.GetCart();
        cartItems = _cartService.UpdateQuantity(cartItems, productId, quantity);
        HttpContext.Session.SetCart(cartItems);
        _logger.LogInformation("Updated product {ProductId} quantity to {Quantity}", productId, quantity);
        return RedirectToPage();
    }

    public IActionResult OnPostRemove(int productId)
    {
        var cartItems = HttpContext.Session.GetCart();
        cartItems = _cartService.RemoveFromCart(cartItems, productId);
        HttpContext.Session.SetCart(cartItems);
        _logger.LogInformation("Removed product {ProductId} from cart", productId);
        return RedirectToPage();
    }
}
