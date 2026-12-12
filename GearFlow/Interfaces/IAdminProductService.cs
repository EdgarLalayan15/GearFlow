// Контракт административных операций с товарами и категориями.
using GearFlow.InputModels;
using GearFlow.Models;
using GearFlow.Models.Results;

namespace GearFlow.Interfaces;
public interface IAdminProductService
{
    Task<IReadOnlyList<Product>> GetAllAsync();
    Task<Product?> FindAsync(int id);
    Task<IReadOnlyList<Category>> GetCategoriesAsync();
    Task<IReadOnlyList<Category>> GetCategoriesWithCountsAsync();
    Task<OperationResult> CreateAsync(ProductInputModel input);
    Task<OperationResult> UpdateAsync(int productId, ProductInputModel inputModel);
    Task<OperationResult> ArchiveAsync(int id);
    Task<OperationResult> CreateCategoryAsync(string name, string? description);
    Task<OperationResult> DeleteCategoryAsync(int id);
}
