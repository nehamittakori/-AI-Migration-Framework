using LegacyEcommerce.Modern.Web.Domain.Entities;

namespace LegacyEcommerce.Modern.Web.Services.Interfaces;

public interface IProductService
{
    Task<List<Product>> GetAllProductsAsync();

    Task<List<Product>> GetProductsByCategoryAsync(int categoryId);

    Task<Product?> GetProductByIdAsync(int productId);

    Task<List<Product>> SearchProductsAsync(string searchText);

    Task<List<Category>> GetCategoriesAsync();
}
