using LegacyEcommerce.Modern.Web.Domain.Entities;
using LegacyEcommerce.Modern.Web.Services.Interfaces;

namespace LegacyEcommerce.Modern.Web.Services.Implementations;

public class CartService : ICartService
{
    public List<CartItem> AddToCart(List<CartItem> cart, Product product, int quantity)
    {
        cart ??= new List<CartItem>();

        var existingItem = cart.FirstOrDefault(item => item.ProductId == product.ProductId);

        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
        }
        else
        {
            cart.Add(new CartItem
            {
                ProductId = product.ProductId,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = quantity,
                ImageUrl = product.ImageUrl,
            });
        }

        return cart;
    }

    public List<CartItem> RemoveFromCart(List<CartItem> cart, int productId)
    {
        if (cart == null) return new List<CartItem>();

        cart.RemoveAll(item => item.ProductId == productId);
        return cart;
    }

    public List<CartItem> UpdateQuantity(List<CartItem> cart, int productId, int quantity)
    {
        if (cart == null) return new List<CartItem>();

        var item = cart.FirstOrDefault(i => i.ProductId == productId);
        if (item != null)
        {
            item.Quantity = quantity;
        }

        cart.RemoveAll(i => i.Quantity <= 0);
        return cart;
    }

    public decimal GetCartTotal(List<CartItem> cart)
    {
        if (cart == null || cart.Count == 0) return 0;

        return cart.Sum(item => item.TotalPrice);
    }

    public int GetCartItemCount(List<CartItem> cart)
    {
        if (cart == null || cart.Count == 0) return 0;

        return cart.Sum(item => item.Quantity);
    }
}
