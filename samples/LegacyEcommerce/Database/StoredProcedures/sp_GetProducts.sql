USE [LegacyEcommerceDB];
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetProducts
    @CategoryId INT = NULL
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
    WHERE p.IsActive = 1
      AND (@CategoryId IS NULL OR p.CategoryId = @CategoryId)
    ORDER BY p.Name;
END;
GO