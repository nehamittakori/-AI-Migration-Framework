USE [LegacyEcommerceDB];
GO

CREATE OR ALTER PROCEDURE dbo.sp_RegisterUser
    @Username NVARCHAR(100),
    @PasswordHash NVARCHAR(256),
    @Email NVARCHAR(200),
    @FirstName NVARCHAR(100) = NULL,
    @LastName NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Users
        WHERE Username = @Username
    )
    BEGIN
        RAISERROR('Username already exists.', 16, 1);
        RETURN;
    END;

    INSERT INTO dbo.Users
    (
        Username,
        PasswordHash,
        Email,
        FirstName,
        LastName
    )
    VALUES
    (
        @Username,
        @PasswordHash,
        @Email,
        @FirstName,
        @LastName
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS UserId;
END;
GO