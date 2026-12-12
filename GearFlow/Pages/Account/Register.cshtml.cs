// Создание пользователя Identity и назначение роли Customer.
using System.ComponentModel.DataAnnotations;
using GearFlow.Constants;
using GearFlow.Models;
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

    [Compare(nameof(Password), ErrorMessage = "Паролі не співпадають.")]
    public string ConfirmPassword { get; set; } = "";
}
public class RegisterModel : PageModel
{
    private readonly UserManager<ApplicationUser> users;
    public RegisterModel(UserManager<ApplicationUser> users) { this.users = users; }
    [BindProperty] public RegisterInput Input { get; set; } = new();
    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        var email = Input.Email.Trim().ToLowerInvariant();
        if (await users.FindByEmailAsync(email) != null)
        {
            ModelState.AddModelError("", "Цей email вже зареєстрований.");
            return Page();
        }
        var user = new ApplicationUser
        {
            UserName = email, Email = email,
            FullName = Input.FullName.Trim(), EmailConfirmed = true
        };
        var result = await users.CreateAsync(user, Input.Password);
        if (!result.Succeeded)
        {
            foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
            return Page();
        }
        await users.AddToRoleAsync(user, RoleNames.Customer);
        return RedirectToPage("/Account/Login");
    }
}
