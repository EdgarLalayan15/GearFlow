// Обработчик страницы отказа в доступе.
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GearFlow.Pages.Account;

[AllowAnonymous]
public class DeniedModel : PageModel
{
    public void OnGet() { }
}
