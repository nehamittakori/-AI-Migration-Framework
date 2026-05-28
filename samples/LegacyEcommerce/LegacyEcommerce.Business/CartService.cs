using System.Collections.Generic;
using LegacyEcommerce.Models;

namespace LegacyEcommerce.Business
{
    public class CartService : ICartService
    {
        public List<CartItem> AddToCart(List<CartItem> cart, Product product, int quantity)
        {
            if (cart == null)
                cart = new List<CartItem>();

            // LEGACY PATTERN: Manual iteration instead of LINQ
            CartItem existingItem = null;
            foreach (var item in cart)
            {
                if (item.ProductId == product.ProductId)
                {
                    existingItem = item;
                    break;
                }
            }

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
                    ImageUrl = product.ImageUrl
                });
            }

            return cart;
        }

        public List<CartItem> RemoveFromCart(List<CartItem> cart, int productId)
        {
            if (cart == null) return new List<CartItem>();
            cart.RemoveAll(x => x.ProductId == productId);
            return cart;
        }

        public List<CartItem> UpdateQuantity(List<CartItem> cart, int productId, int quantity)
        {
            if (cart == null) return new List<CartItem>();

            foreach (var item in cart)
            {
                if (item.ProductId == productId)
                {
                    item.Quantity = quantity;
                    break;
                }
            }

            cart.RemoveAll(x => x.Quantity <= 0);
            return cart;
        }

        public decimal GetCartTotal(List<CartItem> cart)
        {
            if (cart == null) return 0;
            // LEGACY PATTERN: Manual sum instead of LINQ
            decimal total = 0;
            foreach (var item in cart)
            {
                total += item.TotalPrice;
            }
            return total;
        }

        public int GetCartItemCount(List<CartItem> cart)
        {
            if (cart == null) return 0;
            // LEGACY PATTERN: Manual count instead of LINQ
            int count = 0;
            foreach (var item in cart)
            {
                count += item.Quantity;
            }
            return count;
        }
    }
}