// Поля оформления заказа и их проверки.
using System.ComponentModel.DataAnnotations;

namespace GearFlow.InputModels;
public class CheckoutInputModel
{
    [Required(ErrorMessage = "Вкажіть адресу доставки.")]
    [StringLength(200, MinimumLength = 10, ErrorMessage = "Адреса 10–200 символів.")]
    public string ShippingAddress { get; set; } = "";

    [Required(ErrorMessage = "Вкажіть телефон.")]
    [StringLength(20, MinimumLength = 9, ErrorMessage = "Телефон 9–20 символів.")]
    [RegularExpression(@"^[0-9+\-\s()]+$", ErrorMessage = "Телефон містить недопустимі символи.")]
    public string PhoneNumber { get; set; } = "";
}
