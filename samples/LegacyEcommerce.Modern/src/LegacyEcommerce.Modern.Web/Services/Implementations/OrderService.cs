using LegacyEcommerce.Modern.Web.Data;
using LegacyEcommerce.Modern.Web.Domain.Entities;
using LegacyEcommerce.Modern.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LegacyEcommerce.Modern.Web.Services.Implementations;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<OrderService> _logger;

    public OrderService(ApplicationDbContext context, ILogger<OrderService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<int> CreateOrderAsync(string userId, List<CartItem> cartItems, string shippingAddress)
    {
        _logger.LogInformation("Creating order for user {UserId} with {ItemCount} items", userId, cartItems.Count);

        var totalAmount = cartItems.Sum(item => item.UnitPrice * item.Quantity);

        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var order = new Order
            {
                UserId = userId,
                TotalAmount = totalAmount,
                ShippingAddress = shippingAddress,
                OrderDate = DateTime.UtcNow,
                Status = "Pending",
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            foreach (var cartItem in cartItems)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.OrderId,
                    ProductId = cartItem.ProductId,
                    Quantity = cartItem.Quantity,
                    UnitPrice = cartItem.UnitPrice,
                };

                _context.OrderItems.Add(orderItem);

                // Update stock
                var product = await _context.Products.FindAsync(cartItem.ProductId);
                if (product != null)
                {
                    product.StockQuantity -= cartItem.Quantity;
                }
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            _logger.LogInformation("Order {OrderId} created successfully", order.OrderId);
            return order.OrderId;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Failed to create order for user {UserId}", userId);
            throw;
        }
    }

    public async Task<List<Order>> GetOrdersByUserAsync(string userId)
    {
        _logger.LogInformation("Fetching orders for user {UserId}", userId);

        return await _context.Orders
            .Include(o => o.OrderItems)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<OrderItem>> GetOrderItemsAsync(int orderId)
    {
        _logger.LogInformation("Fetching order items for order {OrderId}", orderId);

        return await _context.OrderItems
            .Include(oi => oi.Product)
            .Where(oi => oi.OrderId == orderId)
            .AsNoTracking()
            .ToListAsync();
    }
}
