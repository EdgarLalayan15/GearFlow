// Строка корзины пользователя.
using System.ComponentModel.DataAnnotations;

namespace GearFlow.Models;
public class CartItem
{
    public int Id { get; set; }

    [Required]
    public string UserID { get; set; } = "";

    public int ProductId { get; set; }

    [Range(1, 20)]
    public int Quantity { get; set; } = 1;

    public ApplicationUser? User { get; set; }
    public Product? Product { get; set; }
}
