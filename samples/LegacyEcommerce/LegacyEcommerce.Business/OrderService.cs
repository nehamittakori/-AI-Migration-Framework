using System.Collections.Generic;
using LegacyEcommerce.Data;
using LegacyEcommerce.Models;

namespace LegacyEcommerce.Business
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;

        public OrderService(IOrderRepository repository)
        {
            _repository = repository;
        }

        public int CreateOrder(int userId, List<CartItem> cartItems, string shippingAddress)
        {
            return _repository.CreateOrder(userId, cartItems, shippingAddress);
        }

        public List<Order> GetOrdersByUser(int userId)
        {
            return _repository.GetOrdersByUser(userId);
        }

        public List<OrderItem> GetOrderItems(int orderId)
        {
            return _repository.GetOrderItems(orderId);
        }
    }
}