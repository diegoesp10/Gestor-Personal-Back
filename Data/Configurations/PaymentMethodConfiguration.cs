using GestorPersonal.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorPersonal.Data.Configurations;

internal sealed class PaymentMethodConfiguration : IEntityTypeConfiguration<PaymentMethod>
{
    public void Configure(EntityTypeBuilder<PaymentMethod> builder)
    {
        builder.ToTable("payment_methods", "dbo", table =>
            table.HasCheckConstraint("CK_payment_methods_last_digits", "[last_digits] LIKE '[0-9][0-9][0-9][0-9]'"));
        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.UserId).HasColumnName("user_id");
        builder.Property(p => p.Kind).HasColumnName("kind").HasConversion<string>().HasColumnType("varchar(10)");
        builder.Property(p => p.Name).HasColumnName("name").HasMaxLength(40);
        builder.Property(p => p.LastDigits).HasColumnName("last_digits").HasColumnType("char(4)");
        builder.HasOne<User>().WithMany().HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.NoAction);
        builder.HasIndex(p => new { p.UserId, p.Name }).IsUnique();
    }
}
