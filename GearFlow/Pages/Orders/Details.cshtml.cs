// Загрузка заказа с проверкой его владельца.
using System.Security.Claims;
using GearFlow.Interfaces;
using GearFlow.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GearFlow.Pages.Orders;

[Authorize]
public class DetailsModel : PageModel
{
    private readonly IOrderService orders;
    public DetailsModel(IOrderService orders) { this.orders = orders; }
    public Order? Order { get; private set; }
    public async Task<IActionResult> OnGetAsync(int id)
    {
        Order = await orders.GetUserOrderDetailsAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!, id);
        if (Order == null) return NotFound();
        return Page();
    }
}
