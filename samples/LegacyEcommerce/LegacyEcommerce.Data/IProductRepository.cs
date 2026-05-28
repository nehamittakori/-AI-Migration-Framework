using System.Collections.Generic;
using LegacyEcommerce.Models;

namespace LegacyEcommerce.Data
{
    public interface IProductRepository
    {
        List<Product> GetAllProducts();

        List<Product> GetProductsByCategory(int categoryId);

        Product GetProductById(int productId);

        List<Product> SearchProducts(string searchText);

        List<Category> GetCategories();
    }
}
