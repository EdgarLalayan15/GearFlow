// Загрузка сводных данных административной страницы.
using GearFlow.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GearFlow.Pages.Admin;

[Authorize(Roles = RoleNames.Admin)]
public class IndexModel : PageModel { public void OnGet() { } }
