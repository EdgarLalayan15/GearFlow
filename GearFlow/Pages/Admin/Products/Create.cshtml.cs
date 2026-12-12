// Проверка формы и создание товара.
using GearFlow.Constants;
using GearFlow.InputModels;
using GearFlow.Interfaces;
using GearFlow.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GearFlow.Pages.Admin.Products;

[Authorize(Roles = RoleNames.Admin)]
public class CreateModel : PageModel
{
    private readonly IAdminProductService admin;
    public CreateModel(IAdminProductService admin) { this.admin = admin; }
    [BindProperty] public ProductInputModel Input { get; set; } = new();
    public IReadOnlyList<Category> Categories { get; private set; } = Array.Empty<Category>();

    public async Task OnGetAsync() { Categories = await admin.GetCategoriesAsync(); }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) { Categories = await admin.GetCategoriesAsync(); return Page(); }
        var r = await admin.CreateAsync(Input);
        if (!r.Success) { ModelState.AddModelError("", r.Error!); Categories = await admin.GetCategoriesAsync(); return Page(); }
        return RedirectToPage("/Admin/Products/Index");
    }
}
