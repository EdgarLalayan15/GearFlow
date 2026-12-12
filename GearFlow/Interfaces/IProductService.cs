// Контракт каталога, поиска и карточки товара.
using GearFlow.Models;

namespace GearFlow.Interfaces;
public interface IProductService
{
    Task<IReadOnlyList<Product>> GetCatalogAsync(string? searchText, int? categoryId, bool onlyInStock, string sortBy);
    Task<Product?> GetDetailsAsync(int productId);
    Task<IReadOnlyList<Category>> GetCategoriesAsync();
}
