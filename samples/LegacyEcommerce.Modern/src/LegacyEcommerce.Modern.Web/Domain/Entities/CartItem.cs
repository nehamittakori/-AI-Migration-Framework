namespace LegacyEcommerce.Modern.Web.Domain.Entities;

/// <summary>
/// Cart item model for session-based shopping cart.
/// Not persisted to database — stored in ISession.
/// </summary>
public class CartItem
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public string? ImageUrl { get; set; }

    public decimal TotalPrice => UnitPrice * Quantity;
}
