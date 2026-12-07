using Microsoft.EntityFrameworkCore;
namespace WebApplicationMVCShoes.Models;
public class ShoesContext(DbContextOptions<ShoesContext> options) : DbContext(options)
{
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Subcategory> Subcategories => Set<Subcategory>();
    public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Size> Sizes => Set<Size>();
    public DbSet<StockItem> StockItems => Set<StockItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Отдельные конфигурации таблиц находятся в Data/Mapping.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ShoesContext).Assembly);
    }
}
