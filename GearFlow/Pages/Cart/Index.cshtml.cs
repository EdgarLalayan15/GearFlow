// Обработчики просмотра и изменения корзины.
using System.Security.Claims;
using GearFlow.Interfaces;
using GearFlow.Models.Results;
using GearFlow.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GearFlow.Pages.Cart;

[Authorize]
public class IndexModel : PageModel
{
    private readonly ICartService cartService;

    public IndexModel(ICartService cartService)
    {
        this.cartService = cartService;
    }

    public CartViewModel Cart { get; private set; } = new();

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task OnGetAsync()
    {
        Cart = await cartService.GetCartAsync(UserId);
    }

    public async Task<IActionResult> OnPostAddAsync(int productId, int quantity)
    {
        var result = await cartService.AddItemAsync(UserId, productId, quantity);
        SetMessage(result, "Товар додано до кошика.");
        return RedirectToPage("/Catalog/Index");
    }

    public async Task<IActionResult> OnPostUpdateAsync(int cartItemId, int quantity)
    {
        var result = await cartService.UpdateQuantityAsync(UserId, cartItemId, quantity);
        SetMessage(result, "Кількість товару змінено.");
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRemoveAsync(int cartItemId)
    {
        var result = await cartService.RemoveItemAsync(UserId, cartItemId);
        SetMessage(result, "Товар видалено з кошика.");
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostClearAsync()
    {
        var result = await cartService.ClearAsync(UserId);
        SetMessage(result, "Кошик очищено.");
        return RedirectToPage();
    }

    private void SetMessage(OperationResult result, string successMessage)
    {
        TempData["Message"] = result.Success
            ? successMessage
            : result.Error ?? "Не вдалося оновити кошик.";
    }
}
