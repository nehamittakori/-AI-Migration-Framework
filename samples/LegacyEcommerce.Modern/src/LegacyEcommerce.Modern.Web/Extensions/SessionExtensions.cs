using System.Text.Json;
using LegacyEcommerce.Modern.Web.Domain.Entities;

namespace LegacyEcommerce.Modern.Web.Extensions;

/// <summary>
/// Typed session extension methods replacing raw Session["key"] access.
/// </summary>
public static class SessionExtensions
{
    private const string CartKey = "Cart";

    public static void SetCart(this ISession session, List<CartItem> cart)
    {
        var json = JsonSerializer.Serialize(cart);
        session.SetString(CartKey, json);
    }

    public static List<CartItem> GetCart(this ISession session)
    {
        var json = session.GetString(CartKey);
        if (string.IsNullOrEmpty(json))
        {
            return new List<CartItem>();
        }

        return JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
    }

    public static void ClearCart(this ISession session)
    {
        session.Remove(CartKey);
    }
}
