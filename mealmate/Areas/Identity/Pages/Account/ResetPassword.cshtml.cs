
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using mealmate.Data;

namespace mealmate.Areas.Identity.Pages.Account;

public class ResetPasswordModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;

    public ResetPasswordModel(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    [BindProperty] public InputModel Input { get; set; } = default!;

    public class InputModel
    {
        [Required] [EmailAddress] public string Email { get; set; } = default!;

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = default!;

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string? ConfirmPassword { get; set; }

        [Required] public string Code { get; set; } = default!;
    }

    // GET handler: decode the reset code and display page
    public IActionResult OnGet(string? code = null)
    {
        if (code == null)
        {
            return BadRequest("A code must be supplied for password reset.");
        }

        Input = new InputModel
        {
            Code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code))
        };

        return Page();
    }

    // POST handler: process password reset
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var user = await _userManager.FindByEmailAsync(Input.Email);
        if (user == null)
            return RedirectToPage("./ResetPasswordConfirmation");

        if (await _userManager.IsLockedOutAsync(user))
        {
            TempData["LockoutMessage"] =
                "You have reached the maximum number of password reset attempts. Please wait 2 hours before trying again.";
            return Page();
        }

        var resetResult = await _userManager.ResetPasswordAsync(user, Input.Code, Input.Password);
        if (resetResult.Succeeded)
        {
            await _userManager.ResetAccessFailedCountAsync(user);
            return RedirectToPage("./ResetPasswordConfirmation");
        }

        await _userManager.AccessFailedAsync(user);
        var updatedUser = await _userManager.FindByIdAsync(user.Id);

        int maxAttempts = 5;
        int attemptsLeft = maxAttempts - updatedUser.AccessFailedCount;

        if (attemptsLeft <= 2 && attemptsLeft > 0)
        {
            TempData["WarningMessage"] =
                $"Warning: You only have {attemptsLeft} password reset attempts left before your account is locked.";
        }

        if (updatedUser.AccessFailedCount >= maxAttempts)
        {
            await _userManager.SetLockoutEndDateAsync(updatedUser, DateTimeOffset.UtcNow.AddHours(2));
            TempData["LockoutMessage"] =
                "You have reached the maximum number of password reset attempts. Please wait 2 hours before trying again.";
        }

        foreach (var error in resetResult.Errors)
            ModelState.AddModelError(string.Empty, error.Description);

        return Page();
    }
}
