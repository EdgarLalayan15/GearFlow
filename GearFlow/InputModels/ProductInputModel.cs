// Поля товара для форм администратора и их проверки.
using System.ComponentModel.DataAnnotations;

namespace GearFlow.InputModels;
public class ProductInputModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть назву.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Назва 3–100 символів.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Вкажіть опис.")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Опис 10–1000 символів.")]
    public string Description { get; set; } = "";

    [Range(0.01, 1_000_000, ErrorMessage = "Ціна від 0.01 до 1 000 000.")]
    public decimal Price { get; set; }

    [Range(0, 100_000, ErrorMessage = "Кількість 0–100 000.")]
    public int StockQuantity { get; set; }

    [StringLength(300)]
    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;

    [Range(1, int.MaxValue, ErrorMessage = "Оберіть категорію.")]
    public int CategoryId { get; set; }
}
