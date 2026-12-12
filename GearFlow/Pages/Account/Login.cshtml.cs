// Проверка учётных данных и вход пользователя.
using System.ComponentModel.DataAnnotations;
using GearFlow.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GearFlow.Pages.Account;

public class LoginInput
{
    [Required(ErrorMessage = "Вкажіть email.")]
    [EmailAddress(ErrorMessage = "Некоректний email.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Введіть пароль.")]
    public string Password { get; set; } = "";
}
public class LoginModel : PageModel
{
    private readonly SignInManager<ApplicationUser> signIn;
    public LoginModel(SignInManager<ApplicationUser> signIn) { this.signIn = signIn; }
    [BindProperty] public LoginInput Input { get; set; } = new();
    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        var result = await signIn.PasswordSignInAsync(Input.Email.Trim().ToLowerInvariant(), Input.Password, true, false);
        if (!result.Succeeded)
        {
            ModelState.AddModelError("", "Невірний email або пароль.");
            return Page();
        }
        return RedirectToPage("/Catalog/Index");
    }
}
