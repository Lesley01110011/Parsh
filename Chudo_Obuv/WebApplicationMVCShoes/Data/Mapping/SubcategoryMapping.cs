using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplicationMVCShoes.Models;

namespace WebApplicationMVCShoes.Data.Mapping;

public sealed class SubcategoryMapping : IEntityTypeConfiguration<Subcategory>
{
    public void Configure(EntityTypeBuilder<Subcategory> e)
    {
        e.ToTable("subcategories");
        e.HasKey(x => x.Id);
        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.CategoryId).HasColumnName("category_id");
        e.Property(x => x.Name).HasColumnName("name");
        e.HasOne(x => x.Category).WithMany(x => x.Subcategories).HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        e.HasIndex(x => new { x.CategoryId, x.Name }).IsUnique();
    }
}
