using LegacyEcommerce.Modern.Web.Domain.Entities;
using LegacyEcommerce.Modern.Web.Extensions;
using LegacyEcommerce.Modern.Web.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LegacyEcommerce.Modern.Web.Pages.Orders;

public class CheckoutModel : PageModel
{
    private readonly IOrderService _orderService;
    private readonly ICartService _cartService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<CheckoutModel> _logger;

    public List<CartItem> CartItems { get; set; } = new();
    public decimal CartTotal { get; set; }

    public CheckoutModel(
        IOrderService orderService,
        ICartService cartService,
        UserManager<ApplicationUser> userManager,
        ILogger<CheckoutModel> logger)
    {
        _orderService = orderService;
        _cartService = cartService;
        _userManager = userManager;
        _logger = logger;
    }

    public void OnGet()
    {
        CartItems = HttpContext.Session.GetCart();
        CartTotal = _cartService.GetCartTotal(CartItems);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var cartItems = HttpContext.Session.GetCart();
        if (!cartItems.Any())
        {
            TempData["ErrorMessage"] = "Your cart is empty.";
            return RedirectToPage("/Cart/Index");
        }

        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToPage("/Account/Login");
        }

        var cartTotal = _cartService.GetCartTotal(cartItems);
        var orderId = await _orderService.CreateOrderAsync(userId, cartItems);
        HttpContext.Session.ClearCart();

        _logger.LogInformation("Order {OrderId} placed by user {UserId}, Total: {Total:C}",
            orderId, userId, cartTotal);

        TempData["SuccessMessage"] = $"Order #{orderId} placed successfully! Total: {cartTotal:C}";
        return RedirectToPage("/Orders/Index");
    }
}
