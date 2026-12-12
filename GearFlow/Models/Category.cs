// Категория каталога и связанные товары.
using System.ComponentModel.DataAnnotations;

namespace GearFlow.Models;
public class Category
{
    public int Id { get; set; }

    [Required, StringLength(60, MinimumLength = 2)]
    public string Name { get; set; } = "";

    [StringLength(250)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
