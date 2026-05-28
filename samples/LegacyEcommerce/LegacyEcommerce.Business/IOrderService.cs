using System.Collections.Generic;
using LegacyEcommerce.Models;

namespace LegacyEcommerce.Business
{
    public interface IOrderService
    {
        int CreateOrder(int userId, List<CartItem> cartItems, string shippingAddress);

        List<Order> GetOrdersByUser(int userId);

        List<OrderItem> GetOrderItems(int orderId);
    }
}
