using System.Collections.Generic;
using LegacyEcommerce.Data;
using LegacyEcommerce.Models;

namespace LegacyEcommerce.Business
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public List<Product> GetAllProducts()
        {
            return _repository.GetAllProducts();
        }

        public List<Product> GetProductsByCategory(int categoryId)
        {
            return _repository.GetProductsByCategory(categoryId);
        }

        public Product GetProductById(int productId)
        {
            return _repository.GetProductById(productId);
        }

        public List<Product> SearchProducts(string searchText)
        {
            return _repository.SearchProducts(searchText);
        }

        public List<Category> GetCategories()
        {
            return _repository.GetCategories();
        }
    }
}