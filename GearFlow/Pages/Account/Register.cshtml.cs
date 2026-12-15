// Создание пользователя Identity и назначение роли Customer.
using System.ComponentModel.DataAnnotations;
using GearFlow.Constants;
using GearFlow.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GearFlow.Pages.Account;

public class RegisterInput
{
    [Required(ErrorMessage = "Вкажіть ім'я.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Ім'я 2–80 символів.")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Вкажіть email.")]
    [EmailAddress(ErrorMessage = "Некоректний email.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Введіть пароль.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Пароль — мінімум 6 символів.")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Підтвердіть пароль.")]
    [Compare(nameof(Password), ErrorMessage = "Паролі не співпадають.")]
    public string ConfirmPassword { get; set; } = "";
}

[AllowAnonymous]
public class RegisterModel : PageModel
{
    private readonly UserManager<ApplicationUser> users;

    public RegisterModel(UserManager<ApplicationUser> users) => this.users = users;

    [BindProperty]
    public RegisterInput Input { get; set; } = new();

    public IActionResult OnGet()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToPage("/Index");

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToPage("/Index");

        if (!ModelState.IsValid)
            return Page();

        var email = Input.Email.Trim().ToLowerInvariant();
        if (await users.FindByEmailAsync(email) != null)
        {
            ModelState.AddModelError(string.Empty, "Цей email вже зареєстрований.");
            return Page();
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = Input.FullName.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            EmailConfirmed = true
        };

        var createResult = await users.CreateAsync(user, Input.Password);
        if (!createResult.Succeeded)
        {
            foreach (var error in createResult.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return Page();
        }

        var roleResult = await users.AddToRoleAsync(user, RoleNames.Customer);
        if (!roleResult.Succeeded)
        {
            await users.DeleteAsync(user);
            foreach (var error in roleResult.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return Page();
        }

        TempData["SuccessMessage"] = "Реєстрацію завершено. Тепер увійдіть до свого акаунта.";
        return RedirectToPage("/Account/Login");
    }
}
