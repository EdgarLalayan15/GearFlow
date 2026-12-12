// Чтение заказов и проверка переходов между статусами.
using GearFlow.Data;
using GearFlow.Interfaces;
using GearFlow.Models;
using GearFlow.Models.Enums;
using GearFlow.Models.Results;
using Microsoft.EntityFrameworkCore;

namespace GearFlow.Services;
public class OrderService : IOrderService
{
    private readonly ApplicationDbContext db;
    public OrderService(ApplicationDbContext db) { this.db = db; }

    public async Task<IReadOnlyList<Order>> GetUserOrdersAsync(string userId) =>
        await db.Orders.Include(o => o.Items).Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAtUtc).ToListAsync();

    public async Task<Order?> GetUserOrderDetailsAsync(string userId, int orderId) =>
        await db.Orders.Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

    public async Task<IReadOnlyList<Order>> GetAllOrdersAsync() =>
        await db.Orders.Include(o => o.Items).Include(o => o.User)
            .OrderByDescending(o => o.CreatedAtUtc).ToListAsync();

    public async Task<OperationResult> ChangeStatusAsync(int orderId, OrderStatus newStatus)
    {
        var order = await db.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
        if (order == null) return OperationResult.Fail("Замовлення не знайдено.");

        var allowed = (order.Status, newStatus) switch
        {
            (OrderStatus.New, OrderStatus.Processing) => true,
            (OrderStatus.Processing, OrderStatus.Completed) => true,
            (OrderStatus.New, OrderStatus.Cancelled) => true,
            _ => false
        };
        if (!allowed) return OperationResult.Fail($"Перехід {order.Status} → {newStatus} заборонено.");

        if (newStatus == OrderStatus.Cancelled)
        {
            var items = await db.OrderItems.Where(i => i.OrderId == orderId).ToListAsync();
            foreach (var i in items)
            {
                var product = await db.Products.FirstOrDefaultAsync(p => p.Id == i.ProductId);
                if (product != null) product.StockQuantity += i.Quantity;
            }
        }

        order.Status = newStatus;
        await db.SaveChangesAsync();
        return OperationResult.Ok();
    }
}
