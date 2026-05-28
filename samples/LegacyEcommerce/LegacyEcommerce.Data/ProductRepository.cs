using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LegacyEcommerce.Models;

namespace LegacyEcommerce.Data
{
    public class ProductRepository : IProductRepository
    {
        public List<Product> GetAllProducts()
        {
            // LEGACY PATTERN: Sync-only stored procedure call that materializes everything eagerly.
            var dataTable = DatabaseHelper.ExecuteStoredProcedure("sp_GetProducts");
            return this.MapProducts(dataTable);
        }

        public List<Product> GetProductsByCategory(int categoryId)
        {
            // LEGACY PATTERN: Repository depends directly on static helper methods.
            var dataTable = DatabaseHelper.ExecuteStoredProcedure(
                "sp_GetProducts",
                new SqlParameter("@CategoryId", categoryId));

            return this.MapProducts(dataTable);
        }

        public Product GetProductById(int productId)
        {
            var dataTable = DatabaseHelper.ExecuteStoredProcedure(
                "sp_GetProductById",
                new SqlParameter("@ProductId", productId));

            if (dataTable.Rows.Count == 0)
            {
                return null;
            }

            return this.MapProduct(dataTable.Rows[0]);
        }

        public List<Product> SearchProducts(string searchText)
        {
            var dataTable = DatabaseHelper.ExecuteStoredProcedureWithParams(
                "SELECT * FROM Products WHERE Name LIKE @SearchText AND IsActive = 1",
                new SqlParameter("@SearchText", "%" + searchText + "%"));

            return this.MapProducts(dataTable);
        }

        public List<Category> GetCategories()
        {
            var dataTable = DatabaseHelper.ExecuteParameterizedQuery(
                "SELECT * FROM Categories WHERE IsActive = 1");

            var categories = new List<Category>();

            foreach (DataRow row in dataTable.Rows)
            {
                var category = new Category();
                category.CategoryId = row["CategoryId"] == DBNull.Value ? 0 : Convert.ToInt32(row["CategoryId"]);
                category.Name = row["Name"] == DBNull.Value ? string.Empty : row["Name"].ToString();
                category.Description = row["Description"] == DBNull.Value ? string.Empty : row["Description"].ToString();
                category.IsActive = row["IsActive"] != DBNull.Value && Convert.ToBoolean(row["IsActive"]);
                categories.Add(category);
            }

            return categories;
        }

        private List<Product> MapProducts(DataTable dataTable)
        {
            var products = new List<Product>();

            foreach (DataRow row in dataTable.Rows)
            {
                products.Add(this.MapProduct(row));
            }

            return products;
        }

        private Product MapProduct(DataRow row)
        {
            // LEGACY PATTERN: Field-by-field mapping without a mapper or ORM.
            var product = new Product();
            product.ProductId = row["ProductId"] == DBNull.Value ? 0 : Convert.ToInt32(row["ProductId"]);
            product.Name = row["Name"] == DBNull.Value ? string.Empty : row["Name"].ToString();
            product.Description = row["Description"] == DBNull.Value ? string.Empty : row["Description"].ToString();
            product.Price = row["Price"] == DBNull.Value ? 0M : Convert.ToDecimal(row["Price"]);
            product.CategoryId = row["CategoryId"] == DBNull.Value ? 0 : Convert.ToInt32(row["CategoryId"]);
            product.CategoryName = row.Table.Columns.Contains("CategoryName") && row["CategoryName"] != DBNull.Value ? row["CategoryName"].ToString() : string.Empty;
            product.StockQuantity = row["StockQuantity"] == DBNull.Value ? 0 : Convert.ToInt32(row["StockQuantity"]);
            product.ImageUrl = row["ImageUrl"] == DBNull.Value ? string.Empty : row["ImageUrl"].ToString();
            product.IsActive = row["IsActive"] != DBNull.Value && Convert.ToBoolean(row["IsActive"]);
            product.CreatedDate = row["CreatedDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(row["CreatedDate"]);
            product.ModifiedDate = row["ModifiedDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(row["ModifiedDate"]);
            return product;
        }
    }
}
