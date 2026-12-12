// Контракт оформления заказа.
using GearFlow.InputModels;
using GearFlow.Models.Results;

namespace GearFlow.Interfaces;
public interface ICheckoutService
{
    Task<CheckoutResult> PlaceOrderAsync(string userId, CheckoutInputModel inputModel);
}
