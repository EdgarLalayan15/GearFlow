// Загрузка всех заказов и обработка смены статуса.
using GearFlow.Constants;
using GearFlow.Interfaces;
using GearFlow.Models;
using GearFlow.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GearFlow.Pages.Admin.Orders;

[Authorize(Roles = RoleNames.Admin)]
public class IndexModel : PageModel
{
    private readonly IOrderService orders;
    public IndexModel(IOrderService orders) { this.orders = orders; }
    public IReadOnlyList<Order> Orders { get; private set; } = Array.Empty<Order>();
    public string? Error { get; private set; }

    public async Task OnGetAsync() { Orders = await orders.GetAllOrdersAsync(); }

    public async Task<IActionResult> OnPostChangeAsync(int id, OrderStatus newStatus)
    {
        var r = await orders.ChangeStatusAsync(id, newStatus);
        if (!r.Success) { Error = r.Error; Orders = await orders.GetAllOrdersAsync(); return Page(); }
        return RedirectToPage("/Admin/Orders/Index");
    }
}
