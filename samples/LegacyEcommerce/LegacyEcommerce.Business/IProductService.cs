using System.Collections.Generic;
using LegacyEcommerce.Models;

namespace LegacyEcommerce.Business
{
    public interface IProductService
    {
        List<Product> GetAllProducts();

        List<Product> GetProductsByCategory(int categoryId);

        Product GetProductById(int productId);

        List<Product> SearchProducts(string searchText);

        List<Category> GetCategories();
    }
}
