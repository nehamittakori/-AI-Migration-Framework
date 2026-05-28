namespace LegacyEcommerce.Modern.Web.Domain.Entities;

public class Order
{
    public int OrderId { get; set; }

    public string UserId { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public string? ShippingAddress { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    public string Status { get; set; } = "Pending";

    // Navigation properties
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
