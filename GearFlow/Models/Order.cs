// Данные заказа и его суммы.
using System.ComponentModel.DataAnnotations;
using GearFlow.Models.Enums;

namespace GearFlow.Models;
public class Order
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";

    [Required, StringLength(40)]
    public string OrderNumber { get; set; } = "";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    [Required, StringLength(200, MinimumLength = 10)]
    public string ShippingAddress { get; set; } = "";

    [Required, StringLength(20, MinimumLength = 9)]
    public string PhoneNumber { get; set; } = "";

    public OrderStatus Status { get; set; } = OrderStatus.New;

    public decimal Subtotal { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal TotalAmount { get; set; }

    public ApplicationUser? User { get; set; }
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
