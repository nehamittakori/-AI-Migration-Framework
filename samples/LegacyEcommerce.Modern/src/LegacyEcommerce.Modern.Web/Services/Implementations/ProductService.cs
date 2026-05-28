using LegacyEcommerce.Modern.Web.Data;
using LegacyEcommerce.Modern.Web.Domain.Entities;
using LegacyEcommerce.Modern.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LegacyEcommerce.Modern.Web.Services.Implementations;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ProductService> _logger;

    public ProductService(ApplicationDbContext context, ILogger<ProductService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<Product>> GetAllProductsAsync()
    {
        _logger.LogInformation("Fetching all active products");

        return await _context.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<Product>> GetProductsByCategoryAsync(int categoryId)
    {
        _logger.LogInformation("Fetching products for category {CategoryId}", categoryId);

        return await _context.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive && p.CategoryId == categoryId)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Product?> GetProductByIdAsync(int productId)
    {
        _logger.LogInformation("Fetching product {ProductId}", productId);

        return await _context.Products
            .Include(p => p.Category)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProductId == productId);
    }

    public async Task<List<Product>> SearchProductsAsync(string searchText)
    {
        _logger.LogInformation("Searching products with text: {SearchText}", searchText);

        return await _context.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive && p.Name.Contains(searchText))
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        _logger.LogInformation("Fetching all active categories");

        return await _context.Categories
            .Where(c => c.IsActive)
            .AsNoTracking()
            .ToListAsync();
    }
}
