USE [LegacyEcommerceDB];
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetOrdersByUser
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        o.OrderId,
        o.UserId,
        o.TotalAmount,
        o.ShippingAddress,
        o.OrderDate,
        o.Status,
        COUNT(oi.OrderItemId) AS ItemCount
    FROM dbo.Orders AS o
    LEFT JOIN dbo.OrderItems AS oi
        ON oi.OrderId = o.OrderId
    WHERE o.UserId = @UserId
    GROUP BY
        o.OrderId,
        o.UserId,
        o.TotalAmount,
        o.ShippingAddress,
        o.OrderDate,
        o.Status
    ORDER BY o.OrderDate DESC, o.OrderId DESC;
END;
GO