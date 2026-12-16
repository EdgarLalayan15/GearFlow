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

        var categories = await db.Categories.ToDictionaryAsync(x => x.Name, x => x.Id);

        if (!await db.Products.AnyAsync())
        {
            db.Products.AddRange(
                new Product { CategoryId = categories["Ноутбуки"], Name = "Lenovo IdeaPad 3", Description = "15.6\" FullHD, Ryzen 5, 16GB RAM, 512GB SSD", Price = 21999m, StockQuantity = 5 },
                new Product { CategoryId = categories["Ноутбуки"], Name = "ASUS TUF Gaming F15", Description = "15.6\" 144Hz, i5-12500H, RTX 3050, 16GB RAM", Price = 34999m, StockQuantity = 3 },
                new Product { CategoryId = categories["Смартфони"], Name = "Samsung Galaxy A54", Description = "6.4\" Super AMOLED, 128GB, 8GB RAM", Price = 12999m, StockQuantity = 10 },
                new Product { CategoryId = categories["Смартфони"], Name = "Xiaomi Redmi Note 12", Description = "6.67\" AMOLED, 128GB, 6GB RAM", Price = 7999m, StockQuantity = 15 },
                new Product { CategoryId = categories["Навушники"], Name = "HyperX Cloud II", Description = "Ігрова гарнітура з мікрофоном, 7.1", Price = 2899m, StockQuantity = 8 },
                new Product { CategoryId = categories["Навушники"], Name = "Sony WH-CH520", Description = "Бездротові накладні навушники, до 50 годин", Price = 2199m, StockQuantity = 12 },
                new Product { CategoryId = categories["Аксесуари"], Name = "Кабель USB-C 2м", Description = "Швидка зарядка 60W, нейлонова оплітка", Price = 349m, StockQuantity = 50 },
                new Product { CategoryId = categories["Аксесуари"], Name = "Чохол для Xiaomi", Description = "Сіліконовий чохол з захистом камери", Price = 199m, StockQuantity = 40 });
            await db.SaveChangesAsync();
        }

        var additionalProducts = new[]
        {
            new Product { CategoryId = categories["Ноутбуки"], Name = "Acer Aspire 5", Description = "15.6\" IPS, Ryzen 7, 16GB RAM, 512GB SSD", Price = 26999m, StockQuantity = 6 },
            new Product { CategoryId = categories["Ноутбуки"], Name = "HP Pavilion 15", Description = "15.6\" IPS, Core i5, 16GB RAM, 512GB SSD", Price = 31999m, StockQuantity = 4 },
            new Product { CategoryId = categories["Смартфони"], Name = "Google Pixel 8", Description = "6.2\" OLED, 128GB, 8GB RAM, камера 50MP", Price = 27999m, StockQuantity = 7 },
            new Product { CategoryId = categories["Смартфони"], Name = "iPhone 15", Description = "6.1\" Super Retina XDR, 128GB, USB-C", Price = 35999m, StockQuantity = 5 },
            new Product { CategoryId = categories["Смартфони"], Name = "Xiaomi Redmi Note 13 Pro", Description = "6.67\" AMOLED, 256GB, 8GB RAM, камера 200MP", Price = 11999m, StockQuantity = 9 },
            new Product { CategoryId = categories["Навушники"], Name = "Logitech G435 Lightspeed", Description = "Бездротова ігрова гарнітура з мікрофоном", Price = 3499m, StockQuantity = 11 },
            new Product { CategoryId = categories["Навушники"], Name = "JBL Tune 720BT", Description = "Бездротові навушники, до 76 годин роботи", Price = 2799m, StockQuantity = 13 },
            new Product { CategoryId = categories["Аксесуари"], Name = "Logitech MX Master 3S", Description = "Бездротова миша з високоточною прокруткою", Price = 4999m, StockQuantity = 8 },
            new Product { CategoryId = categories["Аксесуари"], Name = "Kingston NV2 1TB", Description = "Внутрішній SSD M.2 NVMe обсягом 1TB", Price = 2499m, StockQuantity = 14 },
            new Product { CategoryId = categories["Аксесуари"], Name = "HyperX Alloy Core RGB", Description = "Ігрова мембранна клавіатура з підсвічуванням", Price = 2199m, StockQuantity = 10 },
            new Product { CategoryId = categories["Ноутбуки"], Name = "Lenovo Legion 5", Description = "16-inch IPS, Ryzen 7, RTX 4060, 16GB RAM, 1TB SSD", Price = 52999m, StockQuantity = 2 },
            new Product { CategoryId = categories["Ноутбуки"], Name = "ASUS Zenbook 14 OLED", Description = "14-inch OLED, Core Ultra 5, 16GB RAM, 512GB SSD", Price = 41999m, StockQuantity = 3 },
            new Product { CategoryId = categories["Ноутбуки"], Name = "Dell Inspiron 14", Description = "14-inch FHD+, Core i5, 16GB RAM, 512GB SSD", Price = 35999m, StockQuantity = 4 },
            new Product { CategoryId = categories["Смартфони"], Name = "Samsung Galaxy S24", Description = "6.2-inch Dynamic AMOLED, 256GB, 8GB RAM", Price = 39999m, StockQuantity = 6 },
            new Product { CategoryId = categories["Смартфони"], Name = "OnePlus 12R", Description = "6.78-inch AMOLED, 256GB, 16GB RAM, 5G", Price = 22999m, StockQuantity = 5 },
            new Product { CategoryId = categories["Смартфони"], Name = "Motorola Edge 50 Fusion", Description = "6.7-inch pOLED, 256GB, 12GB RAM, 5G", Price = 16999m, StockQuantity = 8 },
            new Product { CategoryId = categories["Навушники"], Name = "Sony WH-1000XM5", Description = "Бездротові навушники з активним шумозаглушенням", Price = 10999m, StockQuantity = 4 },
            new Product { CategoryId = categories["Навушники"], Name = "Apple AirPods 4", Description = "Бездротові навушники з просторовим аудіо", Price = 6499m, StockQuantity = 9 },
            new Product { CategoryId = categories["Навушники"], Name = "Razer BlackShark V2 X", Description = "Ігрова гарнітура з мікрофоном та 7.1 звуком", Price = 2499m, StockQuantity = 12 },
            new Product { CategoryId = categories["Аксесуари"], Name = "Anker 735 Charger", Description = "Компактний зарядний пристрій GaN потужністю 65W", Price = 2199m, StockQuantity = 15 },
            new Product { CategoryId = categories["Аксесуари"], Name = "TP-Link Archer AX55", Description = "Двохдіапазонний маршрутизатор Wi-Fi 6", Price = 3999m, StockQuantity = 7 },
            new Product { CategoryId = categories["Аксесуари"], Name = "UGREEN USB-C Hub 6-in-1", Description = "USB-C адаптер з HDMI, USB 3.0 та кардридером", Price = 1599m, StockQuantity = 11 }
        };

        var existingProductNames = new HashSet<string>(
            await db.Products.Select(product => product.Name).ToListAsync(),
            StringComparer.OrdinalIgnoreCase);
        var missingProducts = additionalProducts
            .Where(product => existingProductNames.Add(product.Name))
            .ToList();

        if (missingProducts.Count > 0)
        {
            db.Products.AddRange(missingProducts);
            await db.SaveChangesAsync();
        }
    }
}
