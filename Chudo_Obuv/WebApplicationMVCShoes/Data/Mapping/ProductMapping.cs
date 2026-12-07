using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplicationMVCShoes.Models;

namespace WebApplicationMVCShoes.Data.Mapping;

public sealed class ProductMapping : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> e)
    {
        e.ToTable("products");
        e.HasKey(x => x.Id);
        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.SubcategoryId).HasColumnName("subcategory_id");
        e.Property(x => x.ManufacturerId).HasColumnName("manufacturer_id");
        e.Property(x => x.Name).HasColumnName("name");
        e.Property(x => x.Image).HasColumnName("image");
        e.Property(x => x.Description).HasColumnName("description");
        e.Property(x => x.Composition).HasColumnName("composition");
        e.Property(x => x.Price).HasColumnName("price");
        e.HasOne(x => x.Manufacturer).WithMany(x => x.Products).HasForeignKey(x => x.ManufacturerId).OnDelete(DeleteBehavior.Restrict);
        e.HasOne(x => x.Subcategory).WithMany(x => x.Products).HasForeignKey(x => x.SubcategoryId).OnDelete(DeleteBehavior.Restrict);
        e.HasIndex(x => new { x.SubcategoryId, x.ManufacturerId, x.Name }).IsUnique();
    }
}
