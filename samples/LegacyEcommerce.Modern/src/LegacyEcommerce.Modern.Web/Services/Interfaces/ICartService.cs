using LegacyEcommerce.Modern.Web.Domain.Entities;

namespace LegacyEcommerce.Modern.Web.Services.Interfaces;

public interface ICartService
{
    List<CartItem> AddToCart(List<CartItem> cart, Product product, int quantity);

    List<CartItem> RemoveFromCart(List<CartItem> cart, int productId);

    List<CartItem> UpdateQuantity(List<CartItem> cart, int productId, int quantity);

    decimal GetCartTotal(List<CartItem> cart);

    int GetCartItemCount(List<CartItem> cart);
}
