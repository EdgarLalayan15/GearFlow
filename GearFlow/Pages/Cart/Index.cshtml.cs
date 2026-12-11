using System.Security.Claims;
using GearFlow.Interfaces;
using GearFlow.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GearFlow.Pages.Cart;

[Authorize]
public class IndexModel : PageModel
{
    private readonly ICartService cart;
    public IndexModel(ICartService cart) { this.cart = cart; }
    public CartViewModel Cart { get; private set; } = new();
    public string? Error { get; private set; }
    private string Uid => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task OnGetAsync() { Cart = await cart.GetCartAsync(Uid); }

    public async Task<IActionResult> OnPostUpdateAsync(int id, int quantity)
    {
        var r = await cart.UpdateQuantityAsync(Uid, id, quantity);
        if (!r.Success) Error = r.Error;
        Cart = await cart.GetCartAsync(Uid);
        return Page();
    }

    public async Task<IActionResult> OnPostRemoveAsync(int id)
    {
        await cart.RemoveItemAsync(Uid, id);
        return RedirectToPage("/Cart/Index");
    }

    public async Task<IActionResult> OnPostClearAsync()
    {
        await cart.ClearAsync(Uid);
        return RedirectToPage("/Cart/Index");
    }
}
