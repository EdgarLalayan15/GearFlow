// Товар, цена, остаток и состояние публикации.
using System.ComponentModel.DataAnnotations;

namespace GearFlow.Models;
public class Product
{
    public int Id { get; set; }
    public int CategoryId { get; set; }

    [Required, StringLength(100, MinimumLength = 3)]
    public string Name { get; set; } = "";

    [Required, StringLength(1000, MinimumLength = 10)]
    public string Description { get; set; } = "";

    [Range(0.01, 1_000_000)]
    public decimal Price { get; set; }

    [Range(0, 100_000)]
    public int StockQuantity { get; set; }

    [StringLength(300)]
    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public Category? Category { get; set; }
    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
