USE [LegacyEcommerceDB];
GO

SET NOCOUNT ON;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Name = N'Electronics')
BEGIN
    INSERT INTO dbo.Categories (Name, Description)
    VALUES (N'Electronics', N'Devices, accessories, and consumer technology products.');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Name = N'Books')
BEGIN
    INSERT INTO dbo.Categories (Name, Description)
    VALUES (N'Books', N'Fiction, non-fiction, and educational titles for all readers.');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Name = N'Clothing')
BEGIN
    INSERT INTO dbo.Categories (Name, Description)
    VALUES (N'Clothing', N'Apparel and everyday fashion essentials.');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Name = N'Home & Garden')
BEGIN
    INSERT INTO dbo.Categories (Name, Description)
    VALUES (N'Home & Garden', N'Furniture, decor, and tools for home improvement.');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Name = N'Sports')
BEGIN
    INSERT INTO dbo.Categories (Name, Description)
    VALUES (N'Sports', N'Equipment and accessories for fitness and outdoor activities.');
END;
GO

DECLARE @ElectronicsId INT = (SELECT CategoryId FROM dbo.Categories WHERE Name = N'Electronics');
DECLARE @BooksId INT = (SELECT CategoryId FROM dbo.Categories WHERE Name = N'Books');
DECLARE @ClothingId INT = (SELECT CategoryId FROM dbo.Categories WHERE Name = N'Clothing');
DECLARE @HomeGardenId INT = (SELECT CategoryId FROM dbo.Categories WHERE Name = N'Home & Garden');
DECLARE @SportsId INT = (SELECT CategoryId FROM dbo.Categories WHERE Name = N'Sports');

INSERT INTO dbo.Products (Name, Description, Price, CategoryId, StockQuantity, ImageUrl)
SELECT src.Name, src.Description, src.Price, src.CategoryId, src.StockQuantity, src.ImageUrl
FROM
(
    VALUES
        (N'4K Smart TV 55 Inch', N'Ultra HD smart television with HDR support and streaming apps built in.', CAST(649.99 AS DECIMAL(18,2)), @ElectronicsId, 18, N'https://example.com/images/tv-55.jpg'),
        (N'Wireless Noise-Canceling Headphones', N'Over-ear Bluetooth headphones with active noise cancellation and 30-hour battery life.', CAST(199.99 AS DECIMAL(18,2)), @ElectronicsId, 42, N'https://example.com/images/headphones.jpg'),
        (N'Gaming Laptop Pro 15', N'High-performance laptop with dedicated graphics, 16GB RAM, and 1TB SSD.', CAST(1299.00 AS DECIMAL(18,2)), @ElectronicsId, 10, N'https://example.com/images/gaming-laptop.jpg'),
        (N'Portable Bluetooth Speaker', N'Compact waterproof speaker with deep bass and USB-C charging.', CAST(79.95 AS DECIMAL(18,2)), @ElectronicsId, 55, N'https://example.com/images/speaker.jpg'),
        (N'Smart Fitness Watch', N'Health tracking smartwatch with GPS, heart rate monitoring, and sleep insights.', CAST(149.50 AS DECIMAL(18,2)), @ElectronicsId, 27, N'https://example.com/images/fitness-watch.jpg'),
        (N'The Art of Clean Code', N'Practical guide to writing maintainable and readable software.', CAST(34.99 AS DECIMAL(18,2)), @BooksId, 60, N'https://example.com/images/clean-code-book.jpg'),
        (N'Historical Mystery Novel', N'Page-turning mystery set in Victorian London with memorable characters.', CAST(16.95 AS DECIMAL(18,2)), @BooksId, 75, N'https://example.com/images/mystery-novel.jpg'),
        (N'Beginner''s Cookbook', N'Collection of approachable recipes and meal-planning tips for new home cooks.', CAST(24.00 AS DECIMAL(18,2)), @BooksId, 48, N'https://example.com/images/cookbook.jpg'),
        (N'Children''s Adventure Collection', N'Illustrated boxed set of inspiring adventure stories for young readers.', CAST(29.99 AS DECIMAL(18,2)), @BooksId, 32, N'https://example.com/images/childrens-books.jpg'),
        (N'Business Leadership Essentials', N'Strategies for leading teams, improving communication, and driving results.', CAST(21.50 AS DECIMAL(18,2)), @BooksId, 44, N'https://example.com/images/leadership-book.jpg'),
        (N'Men''s Classic Denim Jacket', N'Durable medium-wash denim jacket with button front and chest pockets.', CAST(59.99 AS DECIMAL(18,2)), @ClothingId, 24, N'https://example.com/images/denim-jacket.jpg'),
        (N'Women''s Running Leggings', N'Stretch performance leggings with moisture-wicking fabric and side pocket.', CAST(39.99 AS DECIMAL(18,2)), @ClothingId, 50, N'https://example.com/images/running-leggings.jpg'),
        (N'Unisex Cotton Hoodie', N'Soft fleece-lined hoodie designed for everyday comfort and layering.', CAST(32.50 AS DECIMAL(18,2)), @ClothingId, 65, N'https://example.com/images/hoodie.jpg'),
        (N'Formal Dress Shirt', N'Wrinkle-resistant long-sleeve shirt suitable for office or events.', CAST(44.90 AS DECIMAL(18,2)), @ClothingId, 38, N'https://example.com/images/dress-shirt.jpg'),
        (N'Kids'' Winter Coat', N'Insulated hooded coat with water-resistant outer shell for cold weather.', CAST(69.00 AS DECIMAL(18,2)), @ClothingId, 20, N'https://example.com/images/kids-coat.jpg'),
        (N'Ceramic Dinnerware Set', N'16-piece stoneware dinnerware set for four people.', CAST(89.99 AS DECIMAL(18,2)), @HomeGardenId, 16, N'https://example.com/images/dinnerware.jpg'),
        (N'Indoor Plant Stand', N'Modern wooden plant stand for displaying pots in living rooms and patios.', CAST(49.95 AS DECIMAL(18,2)), @HomeGardenId, 22, N'https://example.com/images/plant-stand.jpg'),
        (N'Cordless Drill Kit', N'20V drill with charger, battery, and carrying case for home projects.', CAST(119.00 AS DECIMAL(18,2)), @HomeGardenId, 14, N'https://example.com/images/drill-kit.jpg'),
        (N'Memory Foam Pillow Set', N'Set of two supportive pillows with breathable hypoallergenic covers.', CAST(54.99 AS DECIMAL(18,2)), @HomeGardenId, 40, N'https://example.com/images/pillow-set.jpg'),
        (N'Outdoor String Lights', N'Weatherproof LED patio lights for gardens, balconies, and events.', CAST(35.75 AS DECIMAL(18,2)), @HomeGardenId, 30, N'https://example.com/images/string-lights.jpg'),
        (N'Professional Yoga Mat', N'Non-slip extra-thick yoga mat ideal for home workouts and studio classes.', CAST(28.99 AS DECIMAL(18,2)), @SportsId, 58, N'https://example.com/images/yoga-mat.jpg'),
        (N'Adjustable Dumbbell Pair', N'Space-saving dumbbells with quick weight adjustment system.', CAST(249.00 AS DECIMAL(18,2)), @SportsId, 12, N'https://example.com/images/dumbbells.jpg'),
        (N'Camping Tent 4 Person', N'Lightweight waterproof tent with easy setup and storage bag.', CAST(179.99 AS DECIMAL(18,2)), @SportsId, 18, N'https://example.com/images/tent.jpg'),
        (N'Road Bike Helmet', N'Lightweight ventilated helmet with adjustable fit for cycling safety.', CAST(64.50 AS DECIMAL(18,2)), @SportsId, 33, N'https://example.com/images/bike-helmet.jpg'),
        (N'Soccer Ball Match Size', N'Durable size 5 soccer ball designed for training and match play.', CAST(22.99 AS DECIMAL(18,2)), @SportsId, 70, N'https://example.com/images/soccer-ball.jpg')
) AS src (Name, Description, Price, CategoryId, StockQuantity, ImageUrl)
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Products p
    WHERE p.Name = src.Name
);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'admin')
BEGIN
    INSERT INTO dbo.Users (Username, PasswordHash, Email, FirstName, LastName, Role, IsActive)
    VALUES
    (
        N'admin',
        N'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F',
        N'admin@legacyecommerce.local',
        N'System',
        N'Administrator',
        N'Admin',
        1
    );
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'testuser')
BEGIN
    INSERT INTO dbo.Users (Username, PasswordHash, Email, FirstName, LastName, Role, IsActive)
    VALUES
    (
        N'testuser',
        N'A665A45920422F9D417E4867EFDC4FB8A04A1F3FFF1FA07E998E86F7F7A27AE3',
        N'testuser@legacyecommerce.local',
        N'Test',
        N'User',
        N'Customer',
        1
    );
END;
GO