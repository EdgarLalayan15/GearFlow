// Обработчики списка товаров администратора.
using GearFlow.Constants;
using GearFlow.Interfaces;
using GearFlow.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GearFlow.Pages.Admin.Products;

[Authorize(Roles = RoleNames.Admin)]
public class IndexModel : PageModel
{
    private readonly IAdminProductService admin;
    public IndexModel(IAdminProductService admin) { this.admin = admin; }
    public IReadOnlyList<Product> Products { get; private set; } = Array.Empty<Product>();
    public async Task OnGetAsync() { Products = await admin.GetAllAsync(); }
    public async Task<IActionResult> OnPostArchiveAsync(int id) { await admin.ArchiveAsync(id); return RedirectToPage("/Admin/Products/Index"); }
}
