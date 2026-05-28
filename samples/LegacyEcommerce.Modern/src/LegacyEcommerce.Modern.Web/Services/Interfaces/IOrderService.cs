using LegacyEcommerce.Modern.Web.Domain.Entities;

namespace LegacyEcommerce.Modern.Web.Services.Interfaces;

public interface IOrderService
{
    Task<int> CreateOrderAsync(string userId, List<CartItem> cartItems, string shippingAddress = "");

    Task<List<Order>> GetOrdersByUserAsync(string userId);

    Task<List<OrderItem>> GetOrderItemsAsync(int orderId);
}
