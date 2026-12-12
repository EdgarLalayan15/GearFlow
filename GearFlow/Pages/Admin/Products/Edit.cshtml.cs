// Загрузка и сохранение изменений товара.
using GearFlow.Constants;
using GearFlow.InputModels;
using GearFlow.Interfaces;
using GearFlow.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GearFlow.Pages.Admin.Products;

[Authorize(Roles = RoleNames.Admin)]
public class EditModel : PageModel
{
    private readonly IAdminProductService admin;
    public EditModel(IAdminProductService admin) { this.admin = admin; }
    [BindProperty] public ProductInputModel Input { get; set; } = new();
    public IReadOnlyList<Category> Categories { get; private set; } = Array.Empty<Category>();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var p = await admin.FindAsync(id);
        if (p == null) return NotFound();
        Input = new ProductInputModel
        {
            Id = p.Id, Name = p.Name, Description = p.Description,
            Price = p.Price, StockQuantity = p.StockQuantity,
            ImageUrl = p.ImageUrl, IsActive = p.IsActive, CategoryId = p.CategoryId
        };
        Categories = await admin.GetCategoriesAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!ModelState.IsValid) { Categories = await admin.GetCategoriesAsync(); return Page(); }
        var r = await admin.UpdateAsync(id, Input);
        if (!r.Success) { ModelState.AddModelError("", r.Error!); Categories = await admin.GetCategoriesAsync(); return Page(); }
        return RedirectToPage("/Admin/Products/Index");
    }
}
