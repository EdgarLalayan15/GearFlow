// Результат оформления заказа.
namespace GearFlow.Models.Results;
public class CheckoutResult
{
    public bool Success { get; init; }
    public int OrderId { get; init; }
    public string? OrderNumber { get; init; }
    public string? Error { get; init; }

    public static CheckoutResult Ok(int orderId, string orderNumber) =>
        new() { Success = true, OrderId = orderId, OrderNumber = orderNumber };
    public static CheckoutResult Fail(string error) =>
        new() { Success = false, Error = error };
}
