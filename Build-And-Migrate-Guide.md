# AI-Driven .NET Legacy Migration — Practical Build & Migrate Guide

## Overview

This guide has two parts:

1. **Part 1** — Build a realistic legacy ASP.NET Web Forms e-commerce app (.NET Framework 4.8)
2. **Part 2** — Use the migration skill file to migrate it to ASP.NET Core 9

---

# PART 1 — Build the Legacy Application

## Goal

Create a realistic enterprise-style ASP.NET Web Forms e-commerce application with intentional legacy patterns. This app is the "test subject" for the AI migration framework.

---

## Step 1: Prerequisites

Install the following before starting:

- [x] Visual Studio 2022 (Community or higher)
- [x] .NET Framework 4.8 Developer Pack
- [x] SQL Server LocalDB (comes with Visual Studio)
- [x] IIS Express (comes with Visual Studio)

---

## Step 2: Create Solution & Projects

### 2.1 Create the Solution

Open Visual Studio → **Create a new project** → **Blank Solution**

- Solution name: `LegacyEcommerce`
- Location: `Q:\source\AI-Migration-Framework\samples\`

### 2.2 Add Projects

Add these 5 projects to the solution (Right-click solution → Add → New Project):

| Project | Template | Framework |
|---------|----------|-----------|
| `LegacyEcommerce.Web` | ASP.NET Web Forms Application (.NET Framework) | 4.8 |
| `LegacyEcommerce.Business` | Class Library (.NET Framework) | 4.8 |
| `LegacyEcommerce.Data` | Class Library (.NET Framework) | 4.8 |
| `LegacyEcommerce.Models` | Class Library (.NET Framework) | 4.8 |
| `LegacyEcommerce.Utilities` | Class Library (.NET Framework) | 4.8 |

### 2.3 Set Project References

```
LegacyEcommerce.Web
  → references LegacyEcommerce.Business
  → references LegacyEcommerce.Models
  → references LegacyEcommerce.Utilities

LegacyEcommerce.Business
  → references LegacyEcommerce.Data
  → references LegacyEcommerce.Models

LegacyEcommerce.Data
  → references LegacyEcommerce.Models

LegacyEcommerce.Utilities
  → references LegacyEcommerce.Models
```

### 2.4 Final Folder Structure

```
LegacyEcommerce/
│
├── LegacyEcommerce.sln
│
├── LegacyEcommerce.Web/
│   ├── Pages/
│   │   ├── Products.aspx / Products.aspx.cs
│   │   ├── ProductDetails.aspx / ProductDetails.aspx.cs
│   │   ├── Cart.aspx / Cart.aspx.cs
│   │   ├── Checkout.aspx / Checkout.aspx.cs
│   │   ├── Orders.aspx / Orders.aspx.cs
│   │   ├── Login.aspx / Login.aspx.cs
│   │   ├── Register.aspx / Register.aspx.cs
│   │   └── Profile.aspx / Profile.aspx.cs
│   ├── MasterPages/
│   │   └── Site.Master / Site.Master.cs
│   ├── Web.config
│   ├── Global.asax / Global.asax.cs
│   └── Default.aspx / Default.aspx.cs
│
├── LegacyEcommerce.Business/
│   ├── ProductService.cs
│   ├── OrderService.cs
│   ├── CartService.cs
│   └── UserService.cs
│
├── LegacyEcommerce.Data/
│   ├── DatabaseHelper.cs
│   ├── ProductRepository.cs
│   ├── OrderRepository.cs
│   └── UserRepository.cs
│
├── LegacyEcommerce.Models/
│   ├── Product.cs
│   ├── Category.cs
│   ├── CartItem.cs
│   ├── Order.cs
│   ├── OrderItem.cs
│   └── User.cs
│
├── LegacyEcommerce.Utilities/
│   ├── StringHelper.cs
│   ├── EmailHelper.cs
│   ├── ValidationHelper.cs
│   └── ConfigHelper.cs
│
└── Database/
    ├── CreateDatabase.sql
    ├── SeedData.sql
    └── StoredProcedures/
        ├── sp_GetProducts.sql
        ├── sp_GetProductById.sql
        ├── sp_CreateOrder.sql
        ├── sp_GetOrdersByUser.sql
        ├── sp_LoginUser.sql
        └── sp_RegisterUser.sql
```

---

## Step 3: Create the Database

### 3.1 Create Database Script

File: `Database/CreateDatabase.sql`

```sql
CREATE DATABASE LegacyEcommerceDB;
GO

USE LegacyEcommerceDB;
GO

CREATE TABLE Categories (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500),
    IsActive BIT DEFAULT 1
);

CREATE TABLE Products (
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX),
    Price DECIMAL(18,2) NOT NULL,
    CategoryId INT FOREIGN KEY REFERENCES Categories(CategoryId),
    StockQuantity INT DEFAULT 0,
    ImageUrl NVARCHAR(500),
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE(),
    ModifiedDate DATETIME DEFAULT GETDATE()
);

CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    Email NVARCHAR(200) NOT NULL,
    FirstName NVARCHAR(100),
    LastName NVARCHAR(100),
    Role NVARCHAR(50) DEFAULT 'Customer',
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE(),
    LastLoginDate DATETIME
);

CREATE TABLE Orders (
    OrderId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT FOREIGN KEY REFERENCES Users(UserId),
    TotalAmount DECIMAL(18,2) NOT NULL,
    ShippingAddress NVARCHAR(500),
    OrderDate DATETIME DEFAULT GETDATE(),
    Status NVARCHAR(50) DEFAULT 'Pending'
);

CREATE TABLE OrderItems (
    OrderItemId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT FOREIGN KEY REFERENCES Orders(OrderId),
    ProductId INT FOREIGN KEY REFERENCES Products(ProductId),
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL
);
```

### 3.2 Seed Data Script

File: `Database/SeedData.sql`

```sql
USE LegacyEcommerceDB;
GO

-- Categories
INSERT INTO Categories (Name, Description) VALUES
('Electronics', 'Electronic devices and gadgets'),
('Books', 'Physical and digital books'),
('Clothing', 'Apparel and accessories'),
('Home & Garden', 'Home improvement and gardening'),
('Sports', 'Sports equipment and gear');

-- Products (20+ for realism)
INSERT INTO Products (Name, Description, Price, CategoryId, StockQuantity, ImageUrl) VALUES
('Laptop Pro 15', 'High performance 15-inch laptop', 1299.99, 1, 50, '/images/laptop.jpg'),
('Wireless Mouse', 'Ergonomic wireless mouse', 29.99, 1, 200, '/images/mouse.jpg'),
('USB-C Hub', '7-in-1 USB-C adapter', 49.99, 1, 150, '/images/hub.jpg'),
('Mechanical Keyboard', 'RGB mechanical keyboard', 89.99, 1, 100, '/images/keyboard.jpg'),
('Monitor 27"', '4K IPS monitor', 449.99, 1, 30, '/images/monitor.jpg'),
('C# in Depth', 'Advanced C# programming by Jon Skeet', 49.99, 2, 75, '/images/csharp.jpg'),
('Clean Code', 'Robert C. Martin classic', 39.99, 2, 60, '/images/cleancode.jpg'),
('Design Patterns', 'Gang of Four patterns book', 54.99, 2, 40, '/images/patterns.jpg'),
('.NET Architecture', 'Building modern .NET apps', 44.99, 2, 55, '/images/dotnet.jpg'),
('SQL Cookbook', 'Practical SQL recipes', 34.99, 2, 80, '/images/sql.jpg'),
('Winter Jacket', 'Waterproof winter jacket', 129.99, 3, 100, '/images/jacket.jpg'),
('Running Shoes', 'Lightweight running shoes', 89.99, 3, 120, '/images/shoes.jpg'),
('Polo Shirt', 'Cotton polo shirt', 34.99, 3, 200, '/images/polo.jpg'),
('Denim Jeans', 'Classic fit denim jeans', 59.99, 3, 150, '/images/jeans.jpg'),
('Garden Tools Set', '5-piece garden tool set', 44.99, 4, 60, '/images/garden.jpg'),
('LED Desk Lamp', 'Adjustable LED desk lamp', 32.99, 4, 90, '/images/lamp.jpg'),
('Throw Pillow Set', 'Decorative pillow set of 4', 29.99, 4, 110, '/images/pillows.jpg'),
('Yoga Mat', 'Non-slip yoga mat', 24.99, 5, 140, '/images/yogamat.jpg'),
('Dumbbells Set', 'Adjustable dumbbells 5-25lbs', 149.99, 5, 45, '/images/dumbbells.jpg'),
('Basketball', 'Official size basketball', 29.99, 5, 80, '/images/basketball.jpg');

-- Default admin user (password: Admin123! — SHA256 hashed)
INSERT INTO Users (Username, PasswordHash, Email, FirstName, LastName, Role)
VALUES ('admin', 'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F',
        'admin@legacyecom.com', 'Admin', 'User', 'Admin');

-- Test customer (password: Test123!)
INSERT INTO Users (Username, PasswordHash, Email, FirstName, LastName, Role)
VALUES ('testuser', 'A665A45920422F9D417E4867EFDC4FB8A04A1F3FFF1FA07E998E86F7F7A27AE3',
        'test@legacyecom.com', 'Test', 'Customer', 'Customer');
```

### 3.3 Stored Procedures

File: `Database/StoredProcedures/sp_GetProducts.sql`
```sql
CREATE PROCEDURE sp_GetProducts
    @CategoryId INT = NULL
AS
BEGIN
    IF @CategoryId IS NULL
        SELECT * FROM Products WHERE IsActive = 1
    ELSE
        SELECT * FROM Products WHERE CategoryId = @CategoryId AND IsActive = 1
END
```

File: `Database/StoredProcedures/sp_GetProductById.sql`
```sql
CREATE PROCEDURE sp_GetProductById
    @ProductId INT
AS
BEGIN
    SELECT p.*, c.Name AS CategoryName
    FROM Products p
    INNER JOIN Categories c ON p.CategoryId = c.CategoryId
    WHERE p.ProductId = @ProductId
END
```

File: `Database/StoredProcedures/sp_CreateOrder.sql`
```sql
CREATE PROCEDURE sp_CreateOrder
    @UserId INT,
    @TotalAmount DECIMAL(18,2),
    @ShippingAddress NVARCHAR(500),
    @OrderId INT OUTPUT
AS
BEGIN
    INSERT INTO Orders (UserId, TotalAmount, ShippingAddress)
    VALUES (@UserId, @TotalAmount, @ShippingAddress)

    SET @OrderId = SCOPE_IDENTITY()
END
```

File: `Database/StoredProcedures/sp_GetOrdersByUser.sql`
```sql
CREATE PROCEDURE sp_GetOrdersByUser
    @UserId INT
AS
BEGIN
    SELECT o.*, COUNT(oi.OrderItemId) AS ItemCount
    FROM Orders o
    LEFT JOIN OrderItems oi ON o.OrderId = oi.OrderId
    WHERE o.UserId = @UserId
    GROUP BY o.OrderId, o.UserId, o.TotalAmount, o.ShippingAddress, o.OrderDate, o.Status
    ORDER BY o.OrderDate DESC
END
```

File: `Database/StoredProcedures/sp_LoginUser.sql`
```sql
CREATE PROCEDURE sp_LoginUser
    @Username NVARCHAR(100),
    @PasswordHash NVARCHAR(256)
AS
BEGIN
    SELECT UserId, Username, Email, FirstName, LastName, Role
    FROM Users
    WHERE Username = @Username AND PasswordHash = @PasswordHash AND IsActive = 1

    -- Update last login
    UPDATE Users SET LastLoginDate = GETDATE()
    WHERE Username = @Username AND PasswordHash = @PasswordHash
END
```

File: `Database/StoredProcedures/sp_RegisterUser.sql`
```sql
CREATE PROCEDURE sp_RegisterUser
    @Username NVARCHAR(100),
    @PasswordHash NVARCHAR(256),
    @Email NVARCHAR(200),
    @FirstName NVARCHAR(100),
    @LastName NVARCHAR(100)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Users WHERE Username = @Username)
    BEGIN
        RAISERROR('Username already exists', 16, 1)
        RETURN
    END

    INSERT INTO Users (Username, PasswordHash, Email, FirstName, LastName)
    VALUES (@Username, @PasswordHash, @Email, @FirstName, @LastName)

    SELECT SCOPE_IDENTITY() AS UserId
END
```

---

## Step 4: Build the Models Layer

### `LegacyEcommerce.Models/Product.cs`

```csharp
using System;

namespace LegacyEcommerce.Models
{
    [Serializable]
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int StockQuantity { get; set; }
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
    }
}
```

### `LegacyEcommerce.Models/Category.cs`

```csharp
using System;

namespace LegacyEcommerce.Models
{
    [Serializable]
    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }
}
```

### `LegacyEcommerce.Models/CartItem.cs`

```csharp
using System;

namespace LegacyEcommerce.Models
{
    [Serializable]
    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public string ImageUrl { get; set; }

        public decimal TotalPrice
        {
            get { return UnitPrice * Quantity; }
        }
    }
}
```

### `LegacyEcommerce.Models/Order.cs`

```csharp
using System;

namespace LegacyEcommerce.Models
{
    [Serializable]
    public class Order
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public decimal TotalAmount { get; set; }
        public string ShippingAddress { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public int ItemCount { get; set; }
    }
}
```

### `LegacyEcommerce.Models/OrderItem.cs`

```csharp
using System;

namespace LegacyEcommerce.Models
{
    [Serializable]
    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public decimal TotalPrice
        {
            get { return UnitPrice * Quantity; }
        }
    }
}
```

### `LegacyEcommerce.Models/User.cs`

```csharp
using System;

namespace LegacyEcommerce.Models
{
    [Serializable]
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime LastLoginDate { get; set; }

        public string FullName
        {
            get { return FirstName + " " + LastName; }
        }
    }
}
```

---

## Step 5: Build the Utilities Layer (Intentional Legacy Patterns)

### `LegacyEcommerce.Utilities/ConfigHelper.cs`

```csharp
using System.Configuration;

namespace LegacyEcommerce.Utilities
{
    // LEGACY PATTERN: Static helper class, no DI
    public static class ConfigHelper
    {
        public static string GetConnectionString()
        {
            return ConfigurationManager.AppSettings["ConnectionString"];
        }

        public static string GetSetting(string key)
        {
            return ConfigurationManager.AppSettings[key];
        }

        public static int GetIntSetting(string key, int defaultValue)
        {
            string value = ConfigurationManager.AppSettings[key];
            int result;
            if (int.TryParse(value, out result))
                return result;
            return defaultValue;
        }
    }
}
```

### `LegacyEcommerce.Utilities/StringHelper.cs`

```csharp
using System;
using System.Security.Cryptography;
using System.Text;

namespace LegacyEcommerce.Utilities
{
    // LEGACY PATTERN: Static utility class
    public static class StringHelper
    {
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("X2"));
                }
                return builder.ToString();
            }
        }

        public static string TruncateString(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength) + "...";
        }

        public static bool IsValidEmail(string email)
        {
            // LEGACY PATTERN: Manual validation instead of using library
            if (string.IsNullOrEmpty(email)) return false;
            return email.Contains("@") && email.Contains(".");
        }

        public static string FormatCurrency(decimal amount)
        {
            return "$" + amount.ToString("N2");
        }
    }
}
```

### `LegacyEcommerce.Utilities/ValidationHelper.cs`

```csharp
using System;

namespace LegacyEcommerce.Utilities
{
    public static class ValidationHelper
    {
        public static bool IsNullOrEmpty(string value)
        {
            return string.IsNullOrEmpty(value);
        }

        public static bool IsValidPrice(decimal price)
        {
            return price > 0;
        }

        public static bool IsValidQuantity(int quantity)
        {
            return quantity > 0 && quantity <= 100;
        }

        // LEGACY PATTERN: Duplicate logic from StringHelper
        public static bool ValidateEmail(string email)
        {
            if (string.IsNullOrEmpty(email)) return false;
            return email.Contains("@") && email.Contains(".");
        }
    }
}
```

### `LegacyEcommerce.Utilities/EmailHelper.cs`

```csharp
using System;
using System.Net.Mail;
using System.Threading;

namespace LegacyEcommerce.Utilities
{
    public static class EmailHelper
    {
        // LEGACY PATTERN: Thread.Sleep, hardcoded values, sync-only
        public static bool SendEmail(string to, string subject, string body)
        {
            try
            {
                string smtpServer = ConfigHelper.GetSetting("SmtpServer");
                if (string.IsNullOrEmpty(smtpServer))
                    smtpServer = "localhost";

                // LEGACY PATTERN: Thread.Sleep for rate limiting
                Thread.Sleep(100);

                // LEGACY PATTERN: In a real app this would send email
                // For POC, just log it
                System.Diagnostics.Debug.WriteLine(
                    string.Format("Email sent to {0}: {1}", to, subject));

                return true;
            }
            catch (Exception ex)
            {
                // LEGACY PATTERN: Swallowing exceptions
                System.Diagnostics.Debug.WriteLine("Email error: " + ex.Message);
                return false;
            }
        }
    }
}
```

---

## Step 6: Build the Data Layer (ADO.NET — Intentional Legacy)

### `LegacyEcommerce.Data/DatabaseHelper.cs`

```csharp
using System;
using System.Data;
using System.Data.SqlClient;
using LegacyEcommerce.Utilities;

namespace LegacyEcommerce.Data
{
    // LEGACY PATTERN: Static database helper with raw ADO.NET
    public static class DatabaseHelper
    {
        public static SqlConnection GetConnection()
        {
            string connStr = ConfigHelper.GetConnectionString();
            return new SqlConnection(connStr);
        }

        public static DataTable ExecuteQuery(string query)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                // LEGACY PATTERN: No parameterization
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);
            }
            return dt;
        }

        public static DataTable ExecuteStoredProcedure(string procName, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(procName, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);
            }
            return dt;
        }

        public static int ExecuteNonQuery(string query)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string query)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                return cmd.ExecuteScalar();
            }
        }
    }
}
```

### `LegacyEcommerce.Data/ProductRepository.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LegacyEcommerce.Models;

namespace LegacyEcommerce.Data
{
    public class ProductRepository
    {
        // LEGACY PATTERN: Sync-only, uses stored procedures
        public List<Product> GetAllProducts()
        {
            DataTable dt = DatabaseHelper.ExecuteStoredProcedure("sp_GetProducts");
            return MapProducts(dt);
        }

        public List<Product> GetProductsByCategory(int categoryId)
        {
            SqlParameter param = new SqlParameter("@CategoryId", categoryId);
            DataTable dt = DatabaseHelper.ExecuteStoredProcedure("sp_GetProducts", param);
            return MapProducts(dt);
        }

        public Product GetProductById(int productId)
        {
            SqlParameter param = new SqlParameter("@ProductId", productId);
            DataTable dt = DatabaseHelper.ExecuteStoredProcedure("sp_GetProductById", param);
            if (dt.Rows.Count > 0)
                return MapProduct(dt.Rows[0]);
            return null;
        }

        // LEGACY PATTERN: SQL injection vulnerability — string concatenation
        public List<Product> SearchProducts(string searchText)
        {
            string query = "SELECT * FROM Products WHERE Name LIKE '%" + searchText + "%' AND IsActive = 1";
            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            return MapProducts(dt);
        }

        public List<Category> GetCategories()
        {
            string query = "SELECT * FROM Categories WHERE IsActive = 1";
            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            List<Category> categories = new List<Category>();
            foreach (DataRow row in dt.Rows)
            {
                categories.Add(new Category
                {
                    CategoryId = Convert.ToInt32(row["CategoryId"]),
                    Name = row["Name"].ToString(),
                    Description = row["Description"].ToString(),
                    IsActive = Convert.ToBoolean(row["IsActive"])
                });
            }
            return categories;
        }

        // LEGACY PATTERN: Large mapping method, no automapper
        private List<Product> MapProducts(DataTable dt)
        {
            List<Product> products = new List<Product>();
            foreach (DataRow row in dt.Rows)
            {
                products.Add(MapProduct(row));
            }
            return products;
        }

        private Product MapProduct(DataRow row)
        {
            Product product = new Product();
            product.ProductId = Convert.ToInt32(row["ProductId"]);
            product.Name = row["Name"].ToString();
            product.Description = row["Description"] != DBNull.Value ? row["Description"].ToString() : "";
            product.Price = Convert.ToDecimal(row["Price"]);
            product.CategoryId = Convert.ToInt32(row["CategoryId"]);
            product.StockQuantity = Convert.ToInt32(row["StockQuantity"]);
            product.ImageUrl = row["ImageUrl"] != DBNull.Value ? row["ImageUrl"].ToString() : "";
            product.IsActive = Convert.ToBoolean(row["IsActive"]);
            product.CreatedDate = Convert.ToDateTime(row["CreatedDate"]);

            if (row.Table.Columns.Contains("CategoryName") && row["CategoryName"] != DBNull.Value)
                product.CategoryName = row["CategoryName"].ToString();

            return product;
        }
    }
}
```

### `LegacyEcommerce.Data/OrderRepository.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LegacyEcommerce.Models;
using LegacyEcommerce.Utilities;

namespace LegacyEcommerce.Data
{
    public class OrderRepository
    {
        // LEGACY PATTERN: Business logic mixed into data layer
        public int CreateOrder(int userId, List<CartItem> cartItems, string shippingAddress)
        {
            decimal totalAmount = 0;
            foreach (var item in cartItems)
            {
                totalAmount += item.UnitPrice * item.Quantity;
            }

            // Create order using stored procedure
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                // LEGACY PATTERN: No transaction wrapper initially, manual transaction
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // Insert order
                    SqlCommand orderCmd = new SqlCommand("sp_CreateOrder", conn, transaction);
                    orderCmd.CommandType = CommandType.StoredProcedure;
                    orderCmd.Parameters.AddWithValue("@UserId", userId);
                    orderCmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                    orderCmd.Parameters.AddWithValue("@ShippingAddress", shippingAddress);

                    SqlParameter outputParam = new SqlParameter("@OrderId", SqlDbType.Int);
                    outputParam.Direction = ParameterDirection.Output;
                    orderCmd.Parameters.Add(outputParam);

                    orderCmd.ExecuteNonQuery();
                    int orderId = Convert.ToInt32(outputParam.Value);

                    // Insert order items — LEGACY PATTERN: inline SQL in a loop
                    foreach (var item in cartItems)
                    {
                        string insertItemQuery = string.Format(
                            "INSERT INTO OrderItems (OrderId, ProductId, Quantity, UnitPrice) VALUES ({0}, {1}, {2}, {3})",
                            orderId, item.ProductId, item.Quantity, item.UnitPrice);
                        SqlCommand itemCmd = new SqlCommand(insertItemQuery, conn, transaction);
                        itemCmd.ExecuteNonQuery();

                        // Update stock — LEGACY PATTERN: SQL string concatenation
                        string updateStock = "UPDATE Products SET StockQuantity = StockQuantity - " +
                            item.Quantity + " WHERE ProductId = " + item.ProductId;
                        SqlCommand stockCmd = new SqlCommand(updateStock, conn, transaction);
                        stockCmd.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    // LEGACY PATTERN: Sending email from data layer
                    EmailHelper.SendEmail("admin@legacyecom.com", "New Order #" + orderId,
                        "A new order has been placed for $" + totalAmount.ToString("N2"));

                    return orderId;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public List<Order> GetOrdersByUser(int userId)
        {
            SqlParameter param = new SqlParameter("@UserId", userId);
            DataTable dt = DatabaseHelper.ExecuteStoredProcedure("sp_GetOrdersByUser", param);

            List<Order> orders = new List<Order>();
            foreach (DataRow row in dt.Rows)
            {
                orders.Add(new Order
                {
                    OrderId = Convert.ToInt32(row["OrderId"]),
                    UserId = Convert.ToInt32(row["UserId"]),
                    TotalAmount = Convert.ToDecimal(row["TotalAmount"]),
                    ShippingAddress = row["ShippingAddress"].ToString(),
                    OrderDate = Convert.ToDateTime(row["OrderDate"]),
                    Status = row["Status"].ToString(),
                    ItemCount = Convert.ToInt32(row["ItemCount"])
                });
            }
            return orders;
        }

        public List<OrderItem> GetOrderItems(int orderId)
        {
            // LEGACY PATTERN: Inline SQL with join
            string query = "SELECT oi.*, p.Name AS ProductName FROM OrderItems oi " +
                           "INNER JOIN Products p ON oi.ProductId = p.ProductId " +
                           "WHERE oi.OrderId = " + orderId;
            DataTable dt = DatabaseHelper.ExecuteQuery(query);

            List<OrderItem> items = new List<OrderItem>();
            foreach (DataRow row in dt.Rows)
            {
                items.Add(new OrderItem
                {
                    OrderItemId = Convert.ToInt32(row["OrderItemId"]),
                    OrderId = Convert.ToInt32(row["OrderId"]),
                    ProductId = Convert.ToInt32(row["ProductId"]),
                    ProductName = row["ProductName"].ToString(),
                    Quantity = Convert.ToInt32(row["Quantity"]),
                    UnitPrice = Convert.ToDecimal(row["UnitPrice"])
                });
            }
            return items;
        }
    }
}
```

### `LegacyEcommerce.Data/UserRepository.cs`

```csharp
using System;
using System.Data;
using System.Data.SqlClient;
using LegacyEcommerce.Models;
using LegacyEcommerce.Utilities;

namespace LegacyEcommerce.Data
{
    public class UserRepository
    {
        public User Login(string username, string password)
        {
            string passwordHash = StringHelper.HashPassword(password);
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Username", username),
                new SqlParameter("@PasswordHash", passwordHash)
            };

            DataTable dt = DatabaseHelper.ExecuteStoredProcedure("sp_LoginUser", parameters);
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new User
                {
                    UserId = Convert.ToInt32(row["UserId"]),
                    Username = row["Username"].ToString(),
                    Email = row["Email"].ToString(),
                    FirstName = row["FirstName"].ToString(),
                    LastName = row["LastName"].ToString(),
                    Role = row["Role"].ToString()
                };
            }
            return null;
        }

        public int Register(string username, string password, string email,
                           string firstName, string lastName)
        {
            string passwordHash = StringHelper.HashPassword(password);
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Username", username),
                new SqlParameter("@PasswordHash", passwordHash),
                new SqlParameter("@Email", email),
                new SqlParameter("@FirstName", firstName),
                new SqlParameter("@LastName", lastName)
            };

            DataTable dt = DatabaseHelper.ExecuteStoredProcedure("sp_RegisterUser", parameters);
            if (dt.Rows.Count > 0)
                return Convert.ToInt32(dt.Rows[0]["UserId"]);
            return -1;
        }

        // LEGACY PATTERN: SQL injection in user lookup
        public User GetUserById(int userId)
        {
            string query = "SELECT * FROM Users WHERE UserId = " + userId;
            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new User
                {
                    UserId = Convert.ToInt32(row["UserId"]),
                    Username = row["Username"].ToString(),
                    Email = row["Email"].ToString(),
                    FirstName = row["FirstName"].ToString(),
                    LastName = row["LastName"].ToString(),
                    Role = row["Role"].ToString(),
                    IsActive = Convert.ToBoolean(row["IsActive"]),
                    CreatedDate = Convert.ToDateTime(row["CreatedDate"])
                };
            }
            return null;
        }
    }
}
```

---

## Step 7: Build the Business Layer

### `LegacyEcommerce.Business/ProductService.cs`

```csharp
using System.Collections.Generic;
using LegacyEcommerce.Data;
using LegacyEcommerce.Models;

namespace LegacyEcommerce.Business
{
    // LEGACY PATTERN: No interface, direct repository instantiation
    public class ProductService
    {
        private ProductRepository _repository = new ProductRepository();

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
```

### `LegacyEcommerce.Business/OrderService.cs`

```csharp
using System.Collections.Generic;
using LegacyEcommerce.Data;
using LegacyEcommerce.Models;

namespace LegacyEcommerce.Business
{
    public class OrderService
    {
        private OrderRepository _repository = new OrderRepository();

        public int CreateOrder(int userId, List<CartItem> cartItems, string shippingAddress)
        {
            return _repository.CreateOrder(userId, cartItems, shippingAddress);
        }

        public List<Order> GetOrdersByUser(int userId)
        {
            return _repository.GetOrdersByUser(userId);
        }

        public List<OrderItem> GetOrderItems(int orderId)
        {
            return _repository.GetOrderItems(orderId);
        }
    }
}
```

### `LegacyEcommerce.Business/UserService.cs`

```csharp
using LegacyEcommerce.Data;
using LegacyEcommerce.Models;

namespace LegacyEcommerce.Business
{
    public class UserService
    {
        private UserRepository _repository = new UserRepository();

        public User Login(string username, string password)
        {
            return _repository.Login(username, password);
        }

        public int Register(string username, string password, string email,
                           string firstName, string lastName)
        {
            return _repository.Register(username, password, email, firstName, lastName);
        }

        public User GetUserById(int userId)
        {
            return _repository.GetUserById(userId);
        }
    }
}
```

### `LegacyEcommerce.Business/CartService.cs`

```csharp
using System.Collections.Generic;
using System.Linq;
using LegacyEcommerce.Models;

namespace LegacyEcommerce.Business
{
    // LEGACY PATTERN: Cart logic that will be called from Session-based code-behind
    public class CartService
    {
        public List<CartItem> AddToCart(List<CartItem> cart, Product product, int quantity)
        {
            if (cart == null)
                cart = new List<CartItem>();

            // Check if product already in cart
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

            // Remove items with zero quantity
            cart.RemoveAll(x => x.Quantity <= 0);
            return cart;
        }

        public decimal GetCartTotal(List<CartItem> cart)
        {
            if (cart == null) return 0;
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
            int count = 0;
            foreach (var item in cart)
            {
                count += item.Quantity;
            }
            return count;
        }
    }
}
```

---

## Step 8: Configure Web.config

In `LegacyEcommerce.Web/Web.config`, ensure these sections exist:

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <appSettings>
    <add key="ConnectionString"
         value="Server=(localdb)\MSSQLLocalDB;Database=LegacyEcommerceDB;Integrated Security=true;" />
    <add key="SmtpServer" value="smtp.company.local" />
    <add key="MaxPageSize" value="20" />
    <add key="SiteName" value="Legacy E-Commerce" />
    <add key="EnableEmailNotifications" value="false" />
    <add key="CurrencySymbol" value="$" />
  </appSettings>

  <system.web>
    <compilation debug="true" targetFramework="4.8" />
    <httpRuntime targetFramework="4.8" />

    <authentication mode="Forms">
      <forms loginUrl="~/Pages/Login.aspx" timeout="30" defaultUrl="~/Default.aspx"
             cookieless="UseCookies" slidingExpiration="true" />
    </authentication>

    <authorization>
      <allow users="*" />
    </authorization>

    <sessionState mode="InProc" timeout="30" />
    <pages masterPageFile="~/MasterPages/Site.Master" />
  </system.web>

  <!-- Protect pages that require login -->
  <location path="Pages/Checkout.aspx">
    <system.web>
      <authorization>
        <deny users="?" />
      </authorization>
    </system.web>
  </location>

  <location path="Pages/Orders.aspx">
    <system.web>
      <authorization>
        <deny users="?" />
      </authorization>
    </system.web>
  </location>

  <location path="Pages/Profile.aspx">
    <system.web>
      <authorization>
        <deny users="?" />
      </authorization>
    </system.web>
  </location>
</configuration>
```

---

## Step 9: Build the Web Pages (Code-Behind with Legacy Patterns)

> **Note:** The ASPX markup is shown in simplified form. Each page uses the Site.Master layout. Code-behind files contain **intentional legacy patterns** — business logic in UI, Session usage, direct `new`'ing of services, ViewState, etc.

### `LegacyEcommerce.Web/Pages/Products.aspx.cs` (example code-behind)

```csharp
using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using LegacyEcommerce.Business;
using LegacyEcommerce.Models;
using LegacyEcommerce.Utilities;

namespace LegacyEcommerce.Web.Pages
{
    public partial class Products : Page
    {
        // LEGACY PATTERN: Direct instantiation, no DI
        private ProductService _productService = new ProductService();
        private CartService _cartService = new CartService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCategories();
                LoadProducts();
            }
        }

        private void LoadCategories()
        {
            var categories = _productService.GetCategories();
            ddlCategory.Items.Clear();
            ddlCategory.Items.Add(new ListItem("All Categories", "0"));
            foreach (var category in categories)
            {
                ddlCategory.Items.Add(new ListItem(category.Name, category.CategoryId.ToString()));
            }
        }

        private void LoadProducts()
        {
            List<Product> products;
            string searchText = txtSearch.Text.Trim();

            if (!string.IsNullOrEmpty(searchText))
            {
                // LEGACY PATTERN: Search text goes directly to SQL (injection risk)
                products = _productService.SearchProducts(searchText);
            }
            else
            {
                int categoryId = Convert.ToInt32(ddlCategory.SelectedValue);
                if (categoryId > 0)
                    products = _productService.GetProductsByCategory(categoryId);
                else
                    products = _productService.GetAllProducts();
            }

            // LEGACY PATTERN: Format data in code-behind
            foreach (var product in products)
            {
                product.Description = StringHelper.TruncateString(product.Description, 100);
            }

            gvProducts.DataSource = products;
            gvProducts.DataBind();

            lblProductCount.Text = "Showing " + products.Count + " products";
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            LoadProducts();
        }

        protected void gvProducts_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "AddToCart")
            {
                int productId = Convert.ToInt32(e.CommandArgument);
                Product product = _productService.GetProductById(productId);

                if (product != null)
                {
                    // LEGACY PATTERN: Session-based cart
                    List<CartItem> cart = Session["Cart"] as List<CartItem>;
                    cart = _cartService.AddToCart(cart, product, 1);
                    Session["Cart"] = cart;

                    // LEGACY PATTERN: Show message via JavaScript alert
                    string script = "alert('Product added to cart!');";
                    ScriptManager.RegisterStartupScript(this, GetType(), "addedToCart", script, true);

                    // Update cart count in master page
                    UpdateCartCount();
                }
            }
        }

        // LEGACY PATTERN: Business logic in UI layer
        private void UpdateCartCount()
        {
            List<CartItem> cart = Session["Cart"] as List<CartItem>;
            int count = _cartService.GetCartItemCount(cart);
            // LEGACY PATTERN: Finding control in master page
            Label lblCartCount = (Label)Master.FindControl("lblCartCount");
            if (lblCartCount != null)
                lblCartCount.Text = count.ToString();
        }
    }
}
```

### `LegacyEcommerce.Web/Pages/Login.aspx.cs` (example code-behind)

```csharp
using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using LegacyEcommerce.Business;
using LegacyEcommerce.Models;

namespace LegacyEcommerce.Web.Pages
{
    public partial class Login : Page
    {
        private UserService _userService = new UserService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Default.aspx");
            }
        }

        // LEGACY PATTERN: All auth logic in code-behind
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Please enter username and password.";
                lblError.Visible = true;
                return;
            }

            User user = _userService.Login(username, password);

            if (user != null)
            {
                // LEGACY PATTERN: Forms Authentication
                FormsAuthentication.SetAuthCookie(user.Username, chkRemember.Checked);

                // LEGACY PATTERN: Storing user info in Session
                Session["UserId"] = user.UserId;
                Session["Username"] = user.Username;
                Session["UserRole"] = user.Role;
                Session["UserFullName"] = user.FullName;

                // LEGACY PATTERN: Redirect with query string check
                string returnUrl = Request.QueryString["ReturnUrl"];
                if (!string.IsNullOrEmpty(returnUrl))
                    Response.Redirect(returnUrl);
                else
                    Response.Redirect("~/Default.aspx");
            }
            else
            {
                lblError.Text = "Invalid username or password.";
                lblError.Visible = true;
            }
        }
    }
}
```

> **Continue this pattern for all remaining pages** (`Cart.aspx.cs`, `Checkout.aspx.cs`, `Orders.aspx.cs`, `Register.aspx.cs`, `Profile.aspx.cs`, `ProductDetails.aspx.cs`). Each should follow the same legacy style: `new` up services, use Session, use ViewState, no async, business logic in code-behind.

---

## Step 10: Build Validation Checklist

Before proceeding to migration, verify:

- [ ] Solution builds with zero errors in Visual Studio
- [ ] Database is created and seeded (run SQL scripts)
- [ ] Application runs in IIS Express (F5)
- [ ] **Products page**: Lists all products, filter by category works, search works
- [ ] **Product details page**: Shows product info, add-to-cart works
- [ ] **Cart page**: Shows cart items, update quantity works, remove works
- [ ] **Login**: Forms authentication works with test user
- [ ] **Register**: Creates new user
- [ ] **Checkout**: Creates order (requires login)
- [ ] **Orders**: Shows order history (requires login)
- [ ] **Profile**: Shows user info (requires login)
- [ ] Session-based cart persists across pages
- [ ] Master page shows cart item count

---

---

# PART 2 — Migrate Using Skill File

## Goal

Use your migration skill file to transform the legacy app to ASP.NET Core 9. These are the steps the AI agent should follow.

---

## Step 1: Pre-Migration Setup

### 1.1 Create Output Directory

```
AI-Migration-Framework/
├── samples/
│   ├── LegacyEcommerce/          ← The legacy app (Part 1)
│   └── ModernEcommerce/          ← Will be created during migration
├── skills/
│   └── YourSkillFile.yaml        ← Your existing skill file
├── build-logs/                   ← Build output logs
└── reports/                      ← Migration reports
```

### 1.2 Git Snapshot

```bash
cd samples/LegacyEcommerce
git init
git add -A
git commit -m "Legacy application baseline — pre-migration"
git tag pre-migration-baseline
```

### 1.3 Copy Legacy to Working Directory

```bash
# Work on a copy, keep original intact
cp -r LegacyEcommerce ModernEcommerce
cd ModernEcommerce
git tag pre-transform-start
```

---

## Step 2: Run Analysis (using skill file's Analyze section)

The AI reads the skill file's `Analyze` rules and scans the legacy codebase:

### 2.1 Detection Tasks

| Detection Rule | What to Scan | Expected Findings |
|---------------|-------------|-------------------|
| DetectWebForms | `*.aspx`, `*.aspx.cs`, `*.Master` | 9 ASPX pages, 1 Master page |
| DetectSessionUsage | `Session["..."]` in all `.cs` files | ~12 usages across pages |
| DetectSystemWeb | `using System.Web.*` references | ~47 references |
| DetectADOdotNET | `SqlConnection`, `SqlCommand`, `DataTable` | All Data layer files |
| DetectStoredProcedures | `CommandType.StoredProcedure` | 6 stored procs |
| DetectConfigManager | `ConfigurationManager.AppSettings` | ConfigHelper + others |
| DetectFormsAuth | `FormsAuthentication.*` | Login.aspx.cs |
| DetectStaticHelpers | `public static class` | 4 utility classes |
| DetectSqlInjection | String concat in SQL queries | 3+ injection points |
| DetectSyncOnly | Methods without `async`/`Task` | All service/repo methods |

### 2.2 Generate Inventory Report

Save to `reports/analysis-report.json` — this feeds into the transformation plan.

---

## Step 3: Module-by-Module Migration Sequence

> **Critical rule:** Migrate one module at a time. Build after each. Never skip validation.

### Recommended order:

```
1. Infrastructure (csproj, config, Program.cs)
2. Models layer (minimal changes)
3. Data layer → EF Core
4. Utilities layer → DI services
5. Business layer → async + interfaces
6. Auth (Forms → Identity + JWT)
7. UI pages (ASPX → Razor Pages or Controllers)
8. Session → Distributed Cache / JWT Claims
```

---

## Step 4: Execute Transformations

### 4.1 Transform Infrastructure

**Convert each `.csproj` to SDK-style targeting `net9.0`**
- Remove old XML project format
- Remove `System.Web` framework references
- Add NuGet packages per skill file's PackageMapping rules
- Create `Program.cs` with service registration
- Create `appsettings.json` from Web.config values

**Git snapshot:** `git tag post-transform-infrastructure`

**Build check:** `dotnet build` — expect errors (System.Web references not yet replaced). Log errors.

### 4.2 Transform Models

- Remove `[Serializable]` attributes (not needed in Core)
- Keep all properties as-is
- Add EF Core navigation properties if needed

**Git snapshot:** `git tag post-transform-models`

### 4.3 Transform Data Layer → EF Core

- Create `EcommerceDbContext` with `DbSet<T>` for each entity
- Replace `DatabaseHelper` static class with `DbContext` injection
- Replace `ProductRepository` → `IProductRepository` + implementation using EF Core
- Replace `OrderRepository` → `IOrderRepository` + implementation
- Replace `UserRepository` → `IUserRepository` + implementation
- Convert all sync methods to async (`Task<T>`, `await`, `CancellationToken`)
- Replace SQL injection points with parameterized LINQ queries
- Map stored procedures to EF Core methods or raw SQL with parameters

**Git snapshot:** `git tag post-transform-data`

**Build check:** `dotnet build` — log errors, run auto-fix if needed.

### 4.4 Transform Utilities → Injectable Services

- `ConfigHelper` → remove (use `IConfiguration` directly)
- `StringHelper` → `IStringService` with DI registration
- `ValidationHelper` → merge into model validation attributes or `IValidationService`
- `EmailHelper` → `IEmailService` with async methods

**Git snapshot:** `git tag post-transform-utilities`

### 4.5 Transform Business Layer

- Add interfaces: `IProductService`, `IOrderService`, `ICartService`, `IUserService`
- Inject repositories via constructor
- Convert all methods to async
- Remove direct `new Repository()` — use DI

**Git snapshot:** `git tag post-transform-business`

**Build check:** `dotnet build`

### 4.6 Transform Authentication

- Remove Forms Authentication
- Add ASP.NET Core Identity OR JWT-based auth
- Replace `FormsAuthentication.SetAuthCookie()` → `SignInManager` or JWT token generation
- Replace `Session["UserId"]` → JWT claims
- Replace `Session["UserRole"]` → JWT claims / policy-based auth
- Update `[Authorize]` attributes on protected endpoints

**Git snapshot:** `git tag post-transform-auth`

### 4.7 Transform UI Layer

- Convert ASPX pages → Razor Pages (`.cshtml` + `PageModel`) OR API Controllers
- Replace server controls (`GridView`, `DropDownList`) → HTML + Tag Helpers or API calls
- Replace code-behind event handlers → `OnGet()`, `OnPost()` handlers
- Replace `ViewState` → `TempData` / model binding
- Replace `Master Page` → `_Layout.cshtml`
- Replace `Response.Redirect()` → `return RedirectToPage()`
- Replace `ScriptManager` alerts → client-side JS/toast notifications

**Git snapshot:** `git tag post-transform-ui`

### 4.8 Transform Session State

| Before | After |
|--------|-------|
| `Session["Cart"]` | `IDistributedCache` (serialize cart to Redis/Memory cache) |
| `Session["UserId"]` | Already handled in Step 4.6 (JWT claims) |
| `Session["Username"]` | Already handled in Step 4.6 (JWT claims) |
| `Session["UserRole"]` | Already handled in Step 4.6 (JWT claims) |
| `Session["UserFullName"]` | Already handled in Step 4.6 (JWT claims) |

**Git snapshot:** `git tag post-transform-session`

---

## Step 5: Build Validation + Auto Fix Loop

After all transformations:

```
1. Run: dotnet restore
2. Run: dotnet build 2>&1 | tee build-logs/build-attempt-1.log
3. Parse errors from log
4. For each error:
   a. Check CommonErrors.yaml for known fix → apply deterministically
   b. If unknown → send error + file context to AI → apply AI-generated fix
5. Repeat (max 5 iterations)
6. If build passes → proceed to Step 6
7. If 5 iterations exhausted → flag remaining errors for manual review
```

### Common Errors You'll Hit

| Error | Cause | Fix |
|-------|-------|-----|
| `CS0234: 'Web' does not exist in 'System'` | System.Web removed | Replace with ASP.NET Core equivalents |
| `CS0103: 'ConfigurationManager' does not exist` | No System.Configuration | Inject `IConfiguration` |
| `CS0246: 'Page' could not be found` | Web Forms base class gone | Convert to `PageModel` or `Controller` |
| `CS0246: 'GridView' could not be found` | Server controls removed | Convert to Razor/HTML |
| `CS1061: 'HttpContext' has no 'Current'` | Static accessor removed | Inject `IHttpContextAccessor` |
| `CS0246: 'FormsAuthentication'` | Forms Auth removed | Use `SignInManager` or JWT |
| `CS0103: 'Session'` | Direct Session access | Use `IDistributedCache` or `HttpContext.Session` |
| `NU1101: Unable to find package` | Wrong package name | Check PackageMapping.yaml |

---

## Step 6: Wire Up Dependency Injection

Ensure `Program.cs` registers everything:

```csharp
var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<EcommerceDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// Repositories
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Services
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IStringService, StringService>();

// Auth
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => { /* config */ });

// Cache (for cart)
builder.Services.AddDistributedMemoryCache(); // Replace with Redis in production

builder.Services.AddRazorPages();

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.Run();
```

---

## Step 7: Run Tests

### 7.1 Add Unit Tests

Create `ModernEcommerce.Tests` project:

```bash
dotnet new xunit -n ModernEcommerce.Tests
dotnet add ModernEcommerce.Tests reference ModernEcommerce
dotnet add ModernEcommerce.Tests package Moq
dotnet add ModernEcommerce.Tests package Microsoft.EntityFrameworkCore.InMemory
```

Test each service:
- ProductService: GetAll, GetByCategory, Search
- CartService: Add, Remove, Update, Total
- OrderService: CreateOrder, GetOrders
- UserService: Login, Register

### 7.2 Run and Verify

```bash
dotnet test --logger "console;verbosity=detailed"
```

---

## Step 8: Functional Verification

### Regression Matrix

| Test Case | Legacy Behavior | Modern Behavior | Pass? |
|-----------|----------------|-----------------|-------|
| List products | Shows 20 products | Same 20 products | ☐ |
| Filter by category | Filters correctly | Same filter results | ☐ |
| Search products | Returns matches | Same matches | ☐ |
| Add to cart | Stores in Session | Stores in cache | ☐ |
| View cart | Shows items + total | Same items + total | ☐ |
| Login | Forms auth cookie | JWT token | ☐ |
| Register | Creates user | Creates user | ☐ |
| Checkout | Creates order | Creates order | ☐ |
| Order history | Shows past orders | Same orders | ☐ |
| Auth protection | Redirects to login | Returns 401/redirects | ☐ |

---

## Step 9: Generate Migration Report

After successful migration, generate a summary:

```json
{
  "migration": {
    "source": ".NET Framework 4.8 / ASP.NET Web Forms",
    "target": ".NET 9 / ASP.NET Core Razor Pages",
    "status": "COMPLETED"
  },
  "metrics": {
    "filesAnalyzed": 28,
    "filesTransformed": 24,
    "manualReviewNeeded": 4,
    "buildErrorsAutoFixed": 42,
    "autoFixIterations": 3,
    "testsWritten": 18,
    "testsPassed": 18
  },
  "improvements": [
    "SQL injection vulnerabilities eliminated (3 fixed)",
    "All methods converted to async",
    "Dependency injection implemented throughout",
    "Forms Authentication replaced with JWT",
    "Session state replaced with distributed cache",
    "Static helpers converted to injectable services"
  ]
}
```

---

## Quick Reference: Legacy → Modern Mapping

| Legacy Pattern | Modern Equivalent |
|---------------|-------------------|
| `.aspx` + `.aspx.cs` | `.cshtml` + `PageModel` (or Controller) |
| `Web.config` | `appsettings.json` |
| `System.Web.UI.Page` | `Microsoft.AspNetCore.Mvc.RazorPages.PageModel` |
| `GridView` | `<table>` + Tag Helpers or component |
| `ViewState` | `TempData` / model binding |
| `Session["key"]` | `IDistributedCache` or JWT claims |
| `ConfigurationManager.AppSettings` | `IConfiguration` |
| `HttpContext.Current` | `IHttpContextAccessor` |
| `FormsAuthentication` | ASP.NET Core Identity + JWT |
| `SqlConnection` / `SqlCommand` | EF Core `DbContext` |
| `DataTable` / `DataAdapter` | LINQ queries returning `List<T>` |
| `Response.Redirect()` | `return RedirectToPage()` |
| `Server.MapPath()` | `IWebHostEnvironment.WebRootPath` |
| `Global.asax` | `Program.cs` middleware pipeline |
| `Site.Master` | `_Layout.cshtml` |
| `new Service()` | Constructor injection via DI |
| `public static class Helper` | `IService` + DI registration |
| Sync methods | `async Task<T>` methods |
