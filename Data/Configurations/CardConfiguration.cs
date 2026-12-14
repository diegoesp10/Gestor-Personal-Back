using GestorPersonal.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorPersonal.Data.Configurations;

internal sealed class CardConfiguration : IEntityTypeConfiguration<Card>
{
    public void Configure(EntityTypeBuilder<Card> builder)
    {
        builder.ToTable("cards", "dbo", table =>
            table.HasCheckConstraint("CK_cards_last_digits", "[last_digits] LIKE '[0-9][0-9][0-9][0-9]'"));
        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.UserId).HasColumnName("user_id");
        builder.Property(c => c.AccountId).HasColumnName("account_id");
        builder.Property(c => c.Name).HasColumnName("name").HasMaxLength(40);
        builder.Property(c => c.LastDigits).HasColumnName("last_digits").HasColumnType("char(4)");
        builder.HasOne<User>().WithMany().HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<Account>().WithMany(a => a.Cards).HasForeignKey(c => c.AccountId).OnDelete(DeleteBehavior.NoAction);
        builder.HasIndex(c => new { c.UserId, c.Name }).IsUnique();
    }
}
