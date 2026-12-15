// Загрузка карточки товара и обработка добавления в корзину.
using System.Security.Claims;
using GearFlow.Interfaces;
using GearFlow.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GearFlow.Pages.Products;
public class DetailsModel : PageModel
{
    private readonly IProductService products;
    private readonly ICartService cart;
    public DetailsModel(IProductService products, ICartService cart) { this.products = products; this.cart = cart; }

    public Product? Product { get; private set; }
    public string? Error { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Product = await products.GetDetailsAsync(id);
        if (Product == null) return NotFound();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, int quantity)
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            var returnUrl = Url.Page("/Products/Details", new { id });
            return RedirectToPage("/Account/Login", new { ReturnUrl = returnUrl });
        }
        Product = await products.GetDetailsAsync(id);
        if (Product == null) return NotFound();
        var uid = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var r = await cart.AddItemAsync(uid, id, quantity);
        if (r.Success) return RedirectToPage("/Cart/Index");
        Error = r.Error;
        return Page();
    }
}
