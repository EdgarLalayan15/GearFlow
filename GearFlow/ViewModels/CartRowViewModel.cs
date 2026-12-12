namespace GearFlow.ViewModels;

// Эту модель строки отдает странице корзины для вывода.
public class CartRowViewModel
{
    public int CartItemId { get; init; }
    public int ProductId { get; init; }
    public string ProductName { get; init; } = "";
    public decimal UnitPrice { get; init; }
    public int Quantity { get; init; }
    public decimal LineTotal => UnitPrice * Quantity;
}
