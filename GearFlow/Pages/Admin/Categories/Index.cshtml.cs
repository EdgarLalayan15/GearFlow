// Обработчики создания категорий и удаления пустых категорий.
using GearFlow.Constants;
using GearFlow.Interfaces;
using GearFlow.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GearFlow.Pages.Admin.Categories;

[Authorize(Roles = RoleNames.Admin)]
public class IndexModel : PageModel
{
    private readonly IAdminProductService admin;
    public IndexModel(IAdminProductService admin) { this.admin = admin; }
    public IReadOnlyList<Category> Categories { get; private set; } = Array.Empty<Category>();
    public string? Error { get; private set; }

    public async Task OnGetAsync() { Categories = await admin.GetCategoriesWithCountsAsync(); }

    public async Task<IActionResult> OnPostAddAsync(string name, string? description)
    {
        var r = await admin.CreateCategoryAsync(name, description);
        if (!r.Success) { Error = r.Error; Categories = await admin.GetCategoriesWithCountsAsync(); return Page(); }
        return RedirectToPage("/Admin/Categories/Index");
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var r = await admin.DeleteCategoryAsync(id);
        if (!r.Success) { Error = r.Error; Categories = await admin.GetCategoriesWithCountsAsync(); return Page(); }
        return RedirectToPage("/Admin/Categories/Index");
    }
}
