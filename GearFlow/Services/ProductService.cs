// Поиск и чтение активных товаров каталога.
using GearFlow.Data;
using GearFlow.Interfaces;
using GearFlow.Models;
using Microsoft.EntityFrameworkCore;

namespace GearFlow.Services;
public class ProductService : IProductService
{
    private readonly ApplicationDbContext db;
    public ProductService(ApplicationDbContext db) { this.db = db; }

    public async Task<IReadOnlyList<Product>> GetCatalogAsync(string? searchText, int? categoryId, bool onlyInStock, string sortBy)
    {
        var q = db.Products.AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.IsActive && p.Category!.IsActive);

        if (!string.IsNullOrWhiteSpace(searchText))
            q = q.Where(p => EF.Functions.Like(p.Name, $"%{searchText.Trim()}%"));

        if (categoryId.HasValue)
            q = q.Where(p => p.CategoryId == categoryId.Value);

        if (onlyInStock)
            q = q.Where(p => p.StockQuantity > 0);

        q = sortBy switch
        {
            "price_asc"  => q.OrderBy(p => p.Price),
            "price_desc" => q.OrderByDescending(p => p.Price),
            _            => q.OrderBy(p => p.Name)
        };

        return await q.ToListAsync();
    }

    public async Task<Product?> GetDetailsAsync(int productId) =>
        await db.Products.AsNoTracking()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == productId && p.IsActive && p.Category!.IsActive);

    public async Task<IReadOnlyList<Category>> GetCategoriesAsync() =>
        await db.Categories.AsNoTracking().Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
}
