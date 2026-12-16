// Логика корзины и проверки владельца её строк.
using GearFlow.Data;
using GearFlow.Interfaces;
using GearFlow.Models;
using GearFlow.Models.Results;
using GearFlow.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GearFlow.Services;
public class CartService : ICartService
{
    private readonly ApplicationDbContext db;
    public CartService(ApplicationDbContext db) { this.db = db; }

    public async Task<CartViewModel> GetCartAsync(string userId)
    {
        var items = await db.CartItems.Include(c => c.Product).Where(c => c.UserID == userId).ToListAsync();
        var rows = items.Select(i => new CartRowViewModel
        {
            CartItemId = i.Id,
            ProductId = i.ProductId,
            ProductName = i.Product?.Name ?? "—",
            UnitPrice = i.Product?.Price ?? 0,
            Quantity = i.Quantity
        }).ToList();
        return new CartViewModel { Rows = rows };
    }

    public async Task<OperationResult> AddItemAsync(string userId, int productId, int quantity)
    {
        if (quantity < 1 || quantity > 20) return OperationResult.Fail("Кількість 1–20.");
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == productId);
        if (product == null || !product.IsActive) return OperationResult.Fail("Товар недоступний.");
        if (product.StockQuantity < quantity) return OperationResult.Fail("Недостатньо на складі.");

        var existing = await db.CartItems.FirstOrDefaultAsync(c => c.UserID == userId && c.ProductId == productId);
        if (existing == null)
            db.CartItems.Add(new CartItem { UserID = userId, ProductId = productId, Quantity = quantity });
        else
        {
            var next = existing.Quantity + quantity;
            if (next > 20) return OperationResult.Fail("У кошику максимум 20 одиниць цього товару.");
            if (next > product.StockQuantity) return OperationResult.Fail("Недостатньо на складі.");
            existing.Quantity = next;
        }
        await db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    public async Task<OperationResult> UpdateQuantityAsync(string userId, int cartItemId, int quantity)
    {
        if (quantity < 1 || quantity > 20) return OperationResult.Fail("Кількість 1–20.");
        var item = await db.CartItems.Include(c => c.Product)
            .FirstOrDefaultAsync(c => c.Id == cartItemId && c.UserID == userId);
        if (item == null) return OperationResult.Fail("Позиції немає в кошику.");
        if (item.Product != null && item.Product.StockQuantity < quantity) return OperationResult.Fail("Недостатньо на складі.");
        item.Quantity = quantity;
        await db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    public async Task<OperationResult> ChangeProductAsync(string userId, int cartItemId, int newProductId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return OperationResult.Fail("Потрібен вхід.");

        var item = await db.CartItems
            .FirstOrDefaultAsync(cartItem => cartItem.Id == cartItemId && cartItem.UserID == userId);
        if (item == null)
            return OperationResult.Fail("Позиції немає в кошику.");

        if (item.ProductId == newProductId)
            return OperationResult.Ok();

        var product = await db.Products
            .Include(candidate => candidate.Category)
            .FirstOrDefaultAsync(candidate =>
                candidate.Id == newProductId &&
                candidate.IsActive &&
                candidate.Category != null &&
                candidate.Category.IsActive);
        if (product == null)
            return OperationResult.Fail("Товар недоступний.");

        if (product.StockQuantity < item.Quantity)
            return OperationResult.Fail("Недостатньо товару на складі.");

        var existingItem = await db.CartItems.FirstOrDefaultAsync(cartItem =>
            cartItem.UserID == userId &&
            cartItem.ProductId == newProductId &&
            cartItem.Id != cartItemId);

        if (existingItem != null)
        {
            var combinedQuantity = existingItem.Quantity + item.Quantity;
            if (combinedQuantity > 20)
                return OperationResult.Fail("У кошику максимум 20 одиниць товару.");

            if (combinedQuantity > product.StockQuantity)
                return OperationResult.Fail("Недостатньо товару на складі.");

            existingItem.Quantity = combinedQuantity;
            db.CartItems.Remove(item);
        }
        else
        {
            item.ProductId = newProductId;
        }

        await db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    public async Task<OperationResult> RemoveItemAsync(string userId, int cartItemId)
    {
        var item = await db.CartItems.FirstOrDefaultAsync(c => c.Id == cartItemId && c.UserID == userId);
        if (item == null) return OperationResult.Fail("Позиції немає в кошику.");
        db.CartItems.Remove(item);
        await db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    public async Task<OperationResult> ClearAsync(string userId)
    {
        var items = await db.CartItems.Where(c => c.UserID == userId).ToListAsync();
        db.CartItems.RemoveRange(items);
        await db.SaveChangesAsync();
        return OperationResult.Ok();
    }
}
