// Загрузка истории заказов текущего пользователя.
using System.Security.Claims;
using GearFlow.Interfaces;
using GearFlow.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GearFlow.Pages.Orders;

[Authorize]
public class IndexModel : PageModel
{
    private readonly IOrderService orders;
    public IndexModel(IOrderService orders) { this.orders = orders; }
    public IReadOnlyList<Order> Orders { get; private set; } = Array.Empty<Order>();
    public async Task OnGetAsync() { Orders = await orders.GetUserOrdersAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!); }
}
