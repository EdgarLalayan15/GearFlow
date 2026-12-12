// Контракт чтения заказов и смены статусов.
using GearFlow.Models;
using GearFlow.Models.Enums;
using GearFlow.Models.Results;

namespace GearFlow.Interfaces;
public interface IOrderService
{
    Task<IReadOnlyList<Order>> GetUserOrdersAsync(string userId);
    Task<Order?> GetUserOrderDetailsAsync(string userId, int orderId);
    Task<IReadOnlyList<Order>> GetAllOrdersAsync();
    Task<OperationResult> ChangeStatusAsync(int orderId, OrderStatus newStatus);
}
