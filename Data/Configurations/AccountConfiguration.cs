using GestorPersonal.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorPersonal.Data.Configurations;

internal sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("accounts", "dbo", table =>
            table.HasCheckConstraint("CK_accounts_last_digits", "[last_digits] LIKE '[0-9][0-9][0-9][0-9]'"));
        builder.Property(a => a.Id).HasColumnName("id");
        builder.Property(a => a.UserId).HasColumnName("user_id");
        builder.Property(a => a.Kind).HasColumnName("kind").HasConversion<string>().HasColumnType("varchar(10)");
        builder.Property(a => a.Name).HasColumnName("name").HasMaxLength(40);
        builder.Property(a => a.LastDigits).HasColumnName("last_digits").HasColumnType("char(4)");
        builder.Property(a => a.OpeningCents).HasColumnName("opening_cents");
        builder.Property(a => a.Provider).HasColumnName("provider").HasMaxLength(80);
        builder.Property(a => a.ExternalId).HasColumnName("external_id").HasMaxLength(200);
        builder.HasOne<User>().WithMany().HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.NoAction);
        builder.HasIndex(a => new { a.UserId, a.Name }).IsUnique();
        builder.HasIndex(a => new { a.UserId, a.Provider, a.ExternalId }).IsUnique()
            .HasFilter("[provider] IS NOT NULL AND [external_id] IS NOT NULL");
    }
}
