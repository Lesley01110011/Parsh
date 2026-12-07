using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplicationMVCShoes.Models;

namespace WebApplicationMVCShoes.Data.Mapping;

public sealed class SizeMapping : IEntityTypeConfiguration<Size>
{
    public void Configure(EntityTypeBuilder<Size> e)
    {
        e.ToTable("sizes");
        e.HasKey(x => x.Id);
        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.Value).HasColumnName("value");
        e.HasIndex(x => x.Value).IsUnique();
    }
}
