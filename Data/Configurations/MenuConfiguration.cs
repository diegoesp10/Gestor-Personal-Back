using GestorPersonal.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorPersonal.Data.Configurations;

internal sealed class MenuConfiguration : IEntityTypeConfiguration<Menu>
{
    public void Configure(EntityTypeBuilder<Menu> builder)
    {
        builder.ToTable("menus", "dbo");
        builder.Property(m => m.Id).HasColumnName("id");
        builder.Property(m => m.UserId).HasColumnName("user_id");
        builder.Property(m => m.Area).HasColumnName("area").HasConversion<string>().HasColumnType("varchar(10)");
        builder.Property(m => m.Name).HasColumnName("name").HasMaxLength(CustomCategory.MaxNameLength);
        builder.Property(m => m.Icon).HasColumnName("icon").HasColumnType("varchar(20)");
        builder.Ignore(m => m.Category);
        builder.HasOne<User>().WithMany().HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.NoAction);
        builder.HasIndex(m => new { m.UserId, m.Area, m.Name }).IsUnique();
    }
}
