using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplicationMVCShoes.Models;

namespace WebApplicationMVCShoes.Data.Mapping;

public sealed class ManufacturerMapping : IEntityTypeConfiguration<Manufacturer>
{
    public void Configure(EntityTypeBuilder<Manufacturer> e)
    {
        e.ToTable("manufacturers");
        e.HasKey(x => x.Id);
        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.Name).HasColumnName("name");
        e.HasIndex(x => x.Name).IsUnique();
    }
}
