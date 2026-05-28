using System.ComponentModel.DataAnnotations;
using LegacyEcommerce.Modern.Web.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LegacyEcommerce.Modern.Web.Pages.Account;

public class ProfileModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<ProfileModel> _logger;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? Email { get; set; }
    public DateTime? CreatedDate { get; set; }

    public ProfileModel(UserManager<ApplicationUser> userManager, ILogger<ProfileModel> logger)
    {
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToPage("/Account/Login");
        }

        Email = user.Email;
        CreatedDate = user.CreatedDate;
        Input = new InputModel
        {
            FirstName = user.FirstName,
            LastName = user.LastName
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToPage("/Account/Login");
        }

        if (!ModelState.IsValid)
        {
            Email = user.Email;
            CreatedDate = user.CreatedDate;
            return Page();
        }

        user.FirstName = Input.FirstName;
        user.LastName = Input.LastName;
        await _userManager.UpdateAsync(user);

        _logger.LogInformation("User {Email} updated profile", user.Email);
        TempData["SuccessMessage"] = "Profile updated successfully.";
        return RedirectToPage();
    }

    public class InputModel
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;
    }
}
