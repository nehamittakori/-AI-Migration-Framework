USE [LegacyEcommerceDB];
GO

CREATE OR ALTER PROCEDURE dbo.sp_CreateOrder
    @UserId INT,
    @TotalAmount DECIMAL(18,2),
    @ShippingAddress NVARCHAR(500),
    @OrderId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Orders
    (
        UserId,
        TotalAmount,
        ShippingAddress
    )
    VALUES
    (
        @UserId,
        @TotalAmount,
        @ShippingAddress
    );

    SET @OrderId = CAST(SCOPE_IDENTITY() AS INT);

    SELECT @OrderId AS OrderId;
END;
GO