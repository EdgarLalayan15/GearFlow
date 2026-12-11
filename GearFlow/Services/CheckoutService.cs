using GearFlow.Data;
using GearFlow.InputModels;
using GearFlow.Interfaces;
using GearFlow.Models;
using GearFlow.Models.Enums;
using GearFlow.Models.Results;
using Microsoft.EntityFrameworkCore;

namespace GearFlow.Services;

public class CheckoutService : ICheckoutService
{
    private const decimal FreeDeliveryThreshold = 3000m;
    private const decimal DeliveryFeeAmount = 150m;

    private readonly ApplicationDbContext db;
    public CheckoutService(ApplicationDbContext db) { this.db = db; }

    public async Task<CheckoutResult> CheckoutAsync(string userId, CheckoutInputModel input)
    {
        if (string.IsNullOrWhiteSpace(userId)) return CheckoutResult.Fail("Потрібен вхід.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            // Шаг 2: CartItem + Product
            var cart = await db.CartItems.Include(c => c.Product)
                .Where(c => c.UserID == userId).ToListAsync();
            if (cart.Count == 0) return CheckoutResult.Fail("Кошик порожній.");

            // Шаг 3: повторная проверка остатков и активности
            foreach (var item in cart)
            {
                if (item.Product == null || !item.Product.IsActive)
                    return CheckoutResult.Fail($"Товар недоступний: {item.Product?.Name ?? "?"}.");
                if (item.Product.StockQuantity < item.Quantity)
                    return CheckoutResult.Fail($"Недостатньо на складі: {item.Product.Name} (залишок {item.Product.StockQuantity}).");
            }

            // Шаги 4–5: subtotal и deliveryFee
            var subtotal = cart.Sum(c => c.Product!.Price * c.Quantity);
            var deliveryFee = subtotal >= FreeDeliveryThreshold ? 0m : DeliveryFeeAmount;
            var total = subtotal + deliveryFee;

            // Шаг 6: Order + OrderItem (snapshots)
            var order = new Order
            {
                UserId = userId,
                OrderNumber = GenerateOrderNumber(),
                CreatedAtUtc = DateTime.UtcNow,
                ShippingAddress = input.ShippingAddress.Trim(),
                PhoneNumber = input.PhoneNumber.Trim(),
                Status = OrderStatus.New,
                Subtotal = subtotal,
                DeliveryFee = deliveryFee,
                TotalAmount = total
            };

            foreach (var item in cart)
            {
                order.Items.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductNameSnapshot = item.Product!.Name,
                    UnitPriceSnapshot = item.Product.Price,
                    Quantity = item.Quantity,
                    LineTotal = item.Product.Price * item.Quantity
                });
                // Шаг 7: уменьшение остатка
                item.Product.StockQuantity -= item.Quantity;
            }

            db.Orders.Add(order);
            db.CartItems.RemoveRange(cart);

            // Шаг 8: SaveChanges + commit
            await db.SaveChangesAsync();
            await tx.CommitAsync();

            return CheckoutResult.Ok(order.Id, order.OrderNumber);
        }
        catch (DbUpdateConcurrencyException)
        {
            await tx.RollbackAsync();
            return CheckoutResult.Fail("Хтось інший змінив залишок. Оновіть кошик і спробуйте ще раз.");
        }
        catch (DbUpdateException)
        {
            await tx.RollbackAsync();
            return CheckoutResult.Fail("Не вдалося оформити замовлення. Спробуйте ще раз.");
        }
    }

    private static string GenerateOrderNumber() =>
        $"GF-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(1000, 9999)}";
}
