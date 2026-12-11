using GearFlow.Models;
using GearFlow.Models.Enums;
using GearFlow.Models.Results;

namespace GearFlow.Interfaces;

public interface IOrderService
{
    Task<IReadOnlyList<Order>> GetMyOrdersAsync(string userId);
    Task<Order?> GetOrderAsync(int orderId, string userId);
    Task<IReadOnlyList<Order>> GetAllOrdersAsync();
    Task<OperationResult> ChangeStatusAsync(int orderId, OrderStatus newStatus);
}
