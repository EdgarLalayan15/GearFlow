// Проверка формы и вызов сервиса оформления заказа.
using System.Security.Claims;
using GearFlow.InputModels;
using GearFlow.Interfaces;
using GearFlow.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GearFlow.Pages.Checkout;

[Authorize]
public class IndexModel : PageModel
{
    private readonly ICartService cartService;
    private readonly ICheckoutService checkoutService;
    public IndexModel(ICartService cartService, ICheckoutService checkoutService)
    {
        this.cartService = cartService;
        this.checkoutService = checkoutService;
    }

    [BindProperty] public CheckoutInputModel Input { get; set; } = new();
    public CartViewModel Cart { get; private set; } = new();
    public string? Error { get; private set; }
    private string Uid => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task OnGetAsync() { Cart = await cartService.GetCartAsync(Uid); }

    public async Task<IActionResult> OnPostAsync()
    {
        Cart = await cartService.GetCartAsync(Uid);
        if (Cart.Rows.Count == 0) { Error = "Кошик порожній."; return Page(); }
        if (!ModelState.IsValid) return Page();

        var result = await checkoutService.PlaceOrderAsync(Uid, Input);
        if (!result.Success) { Error = result.Error; return Page(); }
        return RedirectToPage("/Orders/Details", new { id = result.OrderId });
    }
}
