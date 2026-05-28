USE [LegacyEcommerceDB];
GO

CREATE OR ALTER PROCEDURE dbo.sp_LoginUser
    @Username NVARCHAR(100),
    @PasswordHash NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Users
    SET LastLoginDate = GETDATE()
    WHERE Username = @Username
      AND PasswordHash = @PasswordHash
      AND IsActive = 1;

    SELECT
        UserId,
        Username,
        PasswordHash,
        Email,
        FirstName,
        LastName,
        Role,
        IsActive,
        CreatedDate,
        LastLoginDate
    FROM dbo.Users
    WHERE Username = @Username
      AND PasswordHash = @PasswordHash
      AND IsActive = 1;
END;
GO