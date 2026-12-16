// Проверка формы и вызов сервиса оформления заказа.
using System.Security.Claims;
using GearFlow.InputModels;
using GearFlow.Interfaces;
using GearFlow.Models;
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
    private readonly IProductService productService;

    public IndexModel(
        ICartService cartService,
        ICheckoutService checkoutService,
        IProductService productService)
    {
        this.cartService = cartService;
        this.checkoutService = checkoutService;
        this.productService = productService;
    }

    [BindProperty] public CheckoutInputModel Input { get; set; } = new();
    public CartViewModel Cart { get; private set; } = new();
    public IReadOnlyList<Product> Products { get; private set; } = Array.Empty<Product>();
    public string? Error { get; private set; }
    private string Uid => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task OnGetAsync()
    {
        await LoadPageDataAsync();
        ViewData["CartMessage"] = TempData["CartMessage"] as string;
        ViewData["CartMessageIsError"] = TempData["CartMessageIsError"] as bool? ?? false;
    }

    public async Task<IActionResult> OnPostChangeProductAsync(int cartItemId, int newProductId)
    {
        var result = await cartService.ChangeProductAsync(Uid, cartItemId, newProductId);
        TempData["CartMessage"] = result.Success
            ? "Товар у замовленні змінено."
            : result.Error ?? "Не вдалося змінити товар.";
        TempData["CartMessageIsError"] = !result.Success;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadPageDataAsync();
        if (Cart.Rows.Count == 0) { Error = "Кошик порожній."; return Page(); }
        if (!ModelState.IsValid) return Page();

        var result = await checkoutService.PlaceOrderAsync(Uid, Input);
        if (!result.Success) { Error = result.Error; return Page(); }
        return RedirectToPage("/Orders/Details", new { id = result.OrderId });
    }

    private async Task LoadPageDataAsync()
    {
        Cart = await cartService.GetCartAsync(Uid);
        Products = await productService.GetCatalogAsync(null, null, false, "name");
    }
}
