// Начальные роли и демонстрационные данные для локального запуска.
using GearFlow.Constants;
using GearFlow.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GearFlow.Data;
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider sp)
    {
        var db = sp.GetRequiredService<ApplicationDbContext>();
        var roleMgr = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var userMgr = sp.GetRequiredService<UserManager<ApplicationUser>>();

        var configuration = sp.GetRequiredService<IConfiguration>();

        foreach (var roleName in new[] { RoleNames.Admin, RoleNames.Customer })
        {
            if (!await roleMgr.RoleExistsAsync(roleName))
            {
                var roleResult = await roleMgr.CreateAsync(new IdentityRole(roleName));
                if (!roleResult.Succeeded)
                    throw new InvalidOperationException(
                        $"Не вдалося створити роль {roleName}: " +
                        string.Join(", ", roleResult.Errors.Select(e => e.Description)));
            }
        }

        // Администратор создаётся при заданных локально настройках.
        var adminEmail = configuration["GearFlow:Admin:Email"];
        var adminPassword = configuration["GearFlow:Admin:Password"];

        if (!string.IsNullOrWhiteSpace(adminEmail) &&
            !string.IsNullOrWhiteSpace(adminPassword))
        {
            adminEmail = adminEmail.Trim().ToLowerInvariant();
            var admin = await userMgr.FindByEmailAsync(adminEmail);

            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Адміністратор",
                    EmailConfirmed = true
                };

                var createResult = await userMgr.CreateAsync(admin, adminPassword);
                if (!createResult.Succeeded)
                    throw new InvalidOperationException(
                        "Не вдалося створити Admin: " +
                        string.Join(", ", createResult.Errors.Select(e => e.Description)));
            }

            if (!await userMgr.IsInRoleAsync(admin, RoleNames.Admin))
            {
                var roleResult = await userMgr.AddToRoleAsync(admin, RoleNames.Admin);
                if (!roleResult.Succeeded)
                    throw new InvalidOperationException(
                        "Не вдалося призначити роль Admin: " +
                        string.Join(", ", roleResult.Errors.Select(e => e.Description)));
            }
        }

        if (!await db.Categories.AnyAsync())
        {
            db.Categories.AddRange(
                new Category { Name = "Ноутбуки", Description = "Для роботи та ігор" },
                new Category { Name = "Смартфони", Description = "Сучасні моделі" },
                new Category { Name = "Навушники", Description = "Ігрові та студійні" },
                new Category { Name = "Аксесуари", Description = "Кабелі, чохли, зарядки" });
            await db.SaveChangesAsync();
        }

        if (!await db.Products.AnyAsync())
        {
            var c = await db.Categories.ToDictionaryAsync(x => x.Name, x => x.Id);
            db.Products.AddRange(
                new Product { CategoryId = c["Ноутбуки"], Name = "Lenovo IdeaPad 3", Description = "15.6\" FullHD, Ryzen 5, 16GB RAM, 512GB SSD", Price = 21999m, StockQuantity = 5 },
                new Product { CategoryId = c["Ноутбуки"], Name = "ASUS TUF Gaming F15", Description = "15.6\" 144Hz, i5-12500H, RTX 3050, 16GB RAM", Price = 34999m, StockQuantity = 3 },
                new Product { CategoryId = c["Смартфони"], Name = "Samsung Galaxy A54", Description = "6.4\" Super AMOLED, 128GB, 8GB RAM", Price = 12999m, StockQuantity = 10 },
                new Product { CategoryId = c["Смартфони"], Name = "Xiaomi Redmi Note 12", Description = "6.67\" AMOLED, 128GB, 6GB RAM", Price = 7999m, StockQuantity = 15 },
                new Product { CategoryId = c["Навушники"], Name = "HyperX Cloud II", Description = "Ігрова гарнітура з мікрофоном, 7.1", Price = 2899m, StockQuantity = 8 },
                new Product { CategoryId = c["Навушники"], Name = "Sony WH-CH520", Description = "Бездротові накладні навушники, до 50 годин", Price = 2199m, StockQuantity = 12 },
                new Product { CategoryId = c["Аксесуари"], Name = "Кабель USB-C 2м", Description = "Швидка зарядка 60W, нейлонова оплітка", Price = 349m, StockQuantity = 50 },
                new Product { CategoryId = c["Аксесуари"], Name = "Чохол для Xiaomi", Description = "Сіліконовий чохол з захистом камери", Price = 199m, StockQuantity = 40 });
            await db.SaveChangesAsync();
        }
    }
}
