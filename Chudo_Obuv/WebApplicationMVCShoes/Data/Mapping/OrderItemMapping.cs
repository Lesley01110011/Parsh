using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplicationMVCShoes.Models;

namespace WebApplicationMVCShoes.Data.Mapping;

public sealed class OrderItemMapping : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> e)
    {
        e.ToTable("order_items");
        e.HasKey(x => new { x.OrderId, x.StockItemId });
        e.Property(x => x.OrderId).HasColumnName("order_id");
        e.Property(x => x.StockItemId).HasColumnName("stock_item_id");
        e.Property(x => x.Quantity).HasColumnName("quantity");
        // В SQLite цена хранится в целых копейках, а в C# используется decimal в рублях.
        e.Property(x => x.UnitPrice)
            .HasConversion(v => checked((long)(v * 100m)), v => v / 100m)
            .HasColumnName("unit_price_kopecks").HasColumnType("INTEGER");
        e.HasOne(x => x.StockItem).WithMany(x => x.OrderItems).HasForeignKey(x => x.StockItemId).OnDelete(DeleteBehavior.Restrict);
        e.HasOne(x => x.Order).WithMany(x => x.OrderItems).HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);
    }
}
