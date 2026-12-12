// Контекст EF Core: таблицы магазина, индексы и связи.
using GearFlow.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GearFlow.Data;
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);

        mb.Entity<Category>().HasIndex(c => c.Name).IsUnique();
        mb.Entity<Order>().HasIndex(o => o.OrderNumber).IsUnique();
        mb.Entity<CartItem>().HasIndex(c => new { c.UserID, c.ProductId }).IsUnique();

        mb.Entity<Product>().Property(p => p.Price).HasColumnType("decimal(18,2)");
        mb.Entity<Order>().Property(o => o.Subtotal).HasColumnType("decimal(18,2)");
        mb.Entity<Order>().Property(o => o.DeliveryFee).HasColumnType("decimal(18,2)");
        mb.Entity<Order>().Property(o => o.TotalAmount).HasColumnType("decimal(18,2)");
        mb.Entity<OrderItem>().Property(i => i.UnitPriceSnapshot).HasColumnType("decimal(18,2)");
        mb.Entity<OrderItem>().Property(i => i.LineTotal).HasColumnType("decimal(18,2)");

        mb.Entity<Order>().HasOne(o => o.User).WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Restrict);
        mb.Entity<CartItem>().HasOne(c => c.User).WithMany(u => u.CartItems)
            .HasForeignKey(c => c.UserID).OnDelete(DeleteBehavior.Cascade);
        mb.Entity<OrderItem>().HasOne(i => i.Product).WithMany(p => p.OrderItems)
            .HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);
    }
}
