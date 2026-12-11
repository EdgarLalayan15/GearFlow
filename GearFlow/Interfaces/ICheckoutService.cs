using GearFlow.InputModels;
using GearFlow.Models.Results;

namespace GearFlow.Interfaces;

public interface ICheckoutService
{
    Task<CheckoutResult> CheckoutAsync(string userId, CheckoutInputModel input);
}
