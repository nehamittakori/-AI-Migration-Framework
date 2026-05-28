USE [LegacyEcommerceDB];
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetProductById
    @ProductId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.ProductId,
        p.Name,
        p.Description,
        p.Price,
        p.CategoryId,
        c.Name AS CategoryName,
        p.StockQuantity,
        p.ImageUrl,
        p.IsActive,
        p.CreatedDate,
        p.ModifiedDate
    FROM dbo.Products AS p
    INNER JOIN dbo.Categories AS c
        ON c.CategoryId = p.CategoryId
    WHERE p.ProductId = @ProductId;
END;
GO