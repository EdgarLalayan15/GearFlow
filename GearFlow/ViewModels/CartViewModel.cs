namespace GearFlow.ViewModels;

// Сборка строк, корзин и считется итог на сервере.
public class CartViewModel
{
    public IReadOnlyList<CartRowViewModel> Rows { get; init; } = Array.Empty<CartRowViewModel>();
    public decimal Subtotal => Rows.Sum(r => r.LineTotal);
    public decimal DeliveryFee => Subtotal == 0m || Subtotal >= 3000m ? 0m : 150m;
    public decimal TotalAmount => Subtotal + DeliveryFee;
}
