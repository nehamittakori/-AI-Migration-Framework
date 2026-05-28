using Microsoft.AspNetCore.Identity;

namespace LegacyEcommerce.Modern.Web.Domain.Entities;

/// <summary>
/// Application user extending ASP.NET Core Identity with custom profile fields.
/// Replaces the legacy User model + Forms Authentication.
/// </summary>
public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public DateTime? LastLoginDate { get; set; }

    public string FullName => $"{FirstName} {LastName}".Trim();
}
