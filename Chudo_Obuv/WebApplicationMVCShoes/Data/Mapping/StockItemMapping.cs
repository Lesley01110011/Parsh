using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplicationMVCShoes.Models;

namespace WebApplicationMVCShoes.Data.Mapping;

public sealed class StockItemMapping : IEntityTypeConfiguration<StockItem>
{
    public void Configure(EntityTypeBuilder<StockItem> e)
    {
        e.ToTable("stock_items");
        e.HasKey(x => x.Id);
        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.ProductId).HasColumnName("product_id");
        e.Property(x => x.SizeId).HasColumnName("size_id");
        e.Property(x => x.Quantity).HasColumnName("quantity");
        e.HasOne(x => x.Size).WithMany(x => x.StockItems).HasForeignKey(x => x.SizeId).OnDelete(DeleteBehavior.Restrict);
        e.HasOne(x => x.Product).WithMany(x => x.StockItems).HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        e.HasIndex(x => new { x.ProductId, x.SizeId }).IsUnique();
    }
}
