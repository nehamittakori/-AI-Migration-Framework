using LegacyEcommerce.Modern.Web.Domain.Entities;
using LegacyEcommerce.Modern.Web.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LegacyEcommerce.Modern.Web.Pages.Orders;

public class IndexModel : PageModel
{
    private readonly IOrderService _orderService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<IndexModel> _logger;

    public IList<Order> Orders { get; set; } = new List<Order>();

    public IndexModel(
        IOrderService orderService,
        UserManager<ApplicationUser> userManager,
        ILogger<IndexModel> logger)
    {
        _orderService = orderService;
        _userManager = userManager;
        _logger = logger;
    }

    public async Task OnGetAsync()
    {
        var userId = _userManager.GetUserId(User);
        if (!string.IsNullOrEmpty(userId))
        {
            Orders = (await _orderService.GetOrdersByUserAsync(userId)).ToList();
            _logger.LogInformation("Loaded {Count} orders for user {UserId}", Orders.Count, userId);
        }
    }
}
