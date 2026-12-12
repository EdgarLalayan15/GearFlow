// Административные операции с товарами и категориями.
using GearFlow.Data;
using GearFlow.InputModels;
using GearFlow.Interfaces;
using GearFlow.Models;
using GearFlow.Models.Results;
using Microsoft.EntityFrameworkCore;

namespace GearFlow.Services;
public class AdminProductService : IAdminProductService
{
    private readonly ApplicationDbContext db;
    public AdminProductService(ApplicationDbContext db) { this.db = db; }

    public async Task<IReadOnlyList<Product>> GetAllAsync() =>
        await db.Products.Include(p => p.Category).OrderBy(p => p.Name).ToListAsync();

    public async Task<Product?> FindAsync(int id) =>
        await db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);

    public async Task<IReadOnlyList<Category>> GetCategoriesAsync() =>
        await db.Categories.OrderBy(c => c.Name).ToListAsync();

    public async Task<IReadOnlyList<Category>> GetCategoriesWithCountsAsync() =>
        await db.Categories.Include(c => c.Products).OrderBy(c => c.Name).ToListAsync();

    public async Task<OperationResult> CreateAsync(ProductInputModel input)
    {
        if (!await db.Categories.AnyAsync(c => c.Id == input.CategoryId))
            return OperationResult.Fail("Категорію не знайдено.");
        db.Products.Add(new Product
        {
            CategoryId = input.CategoryId,
            Name = input.Name.Trim(),
            Description = input.Description.Trim(),
            Price = input.Price,
            StockQuantity = input.StockQuantity,
            ImageUrl = input.ImageUrl,
            IsActive = input.IsActive
        });
        await db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    public async Task<OperationResult> UpdateAsync(int productId, ProductInputModel inputModel)
    {
        var p = await db.Products.FirstOrDefaultAsync(x => x.Id == productId);
        if (p == null) return OperationResult.Fail("Товар не знайдено.");
        if (!await db.Categories.AnyAsync(c => c.Id == inputModel.CategoryId))
            return OperationResult.Fail("Категорію не знайдено.");
        p.CategoryId = inputModel.CategoryId;
        p.Name = inputModel.Name.Trim();
        p.Description = inputModel.Description.Trim();
        p.Price = inputModel.Price;
        p.StockQuantity = inputModel.StockQuantity;
        p.ImageUrl = inputModel.ImageUrl;
        p.IsActive = inputModel.IsActive;
        await db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    public async Task<OperationResult> ArchiveAsync(int id)
    {
        var p = await db.Products.FirstOrDefaultAsync(x => x.Id == id);
        if (p == null) return OperationResult.Fail("Товар не знайдено.");
        p.IsActive = false;
        await db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    public async Task<OperationResult> CreateCategoryAsync(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length < 2) return OperationResult.Fail("Назва 2–60.");
        if (await db.Categories.AnyAsync(c => c.Name == name.Trim())) return OperationResult.Fail("Категорія вже існує.");
        db.Categories.Add(new Category { Name = name.Trim(), Description = description?.Trim() });
        await db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    public async Task<OperationResult> DeleteCategoryAsync(int id)
    {
        var c = await db.Categories.Include(x => x.Products).FirstOrDefaultAsync(x => x.Id == id);
        if (c == null) return OperationResult.Fail("Категорію не знайдено.");
        if (c.Products.Any()) return OperationResult.Fail("Не можна видалити категорію з товарами.");
        db.Categories.Remove(c);
        await db.SaveChangesAsync();
        return OperationResult.Ok();
    }
}
