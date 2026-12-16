// Контракт операций с корзиной пользователя.
using GearFlow.Models.Results;
using GearFlow.ViewModels;

namespace GearFlow.Interfaces;
public interface ICartService
{
    Task<CartViewModel> GetCartAsync(string userId);
    Task<OperationResult> AddItemAsync(string userId, int productId, int quantity);
    Task<OperationResult> UpdateQuantityAsync(string userId, int cartItemId, int quantity);
    Task<OperationResult> ChangeProductAsync(string userId, int cartItemId, int newProductId);
    Task<OperationResult> RemoveItemAsync(string userId, int cartItemId);
    Task<OperationResult> ClearAsync(string userId);
}
