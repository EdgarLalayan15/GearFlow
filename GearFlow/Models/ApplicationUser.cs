// Профиль пользователя поверх ASP.NET Core Identity.
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace GearFlow.Models;
public class ApplicationUser : IdentityUser
{
    [Required, StringLength(80, MinimumLength = 2)]
    public string FullName { get; set; } = "";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
