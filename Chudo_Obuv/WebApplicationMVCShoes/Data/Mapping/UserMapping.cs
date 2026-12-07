using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplicationMVCShoes.Models;

namespace WebApplicationMVCShoes.Data.Mapping;

public sealed class UserMapping : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> e)
    {
        e.ToTable("users");
        e.HasKey(x => x.Id);
        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.RoleId).HasColumnName("role_id");
        e.Property(x => x.LastName).HasColumnName("last_name");
        e.Property(x => x.FirstName).HasColumnName("first_name");
        e.Property(x => x.MiddleName).HasColumnName("middle_name");
        e.Property(x => x.Login).HasColumnName("login");
        e.HasOne(x => x.Role).WithMany(x => x.Users).HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
        e.HasIndex(x => x.Login).IsUnique();
    }
}
