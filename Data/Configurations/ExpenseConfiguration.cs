using GestorPersonal.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorPersonal.Data.Configurations;

internal sealed class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.ToTable("expenses", "dbo", table => table.HasCheckConstraint("CK_expenses_cents", "[cents] > 0"));
        builder.Property(e => e.Id).HasColumnName("id");
        builder.Property(e => e.UserId).HasColumnName("user_id");
        builder.Property(e => e.Date).HasColumnName("date");
        builder.Property(e => e.Title).HasColumnName("title").HasMaxLength(100);
        builder.Property(e => e.Description).HasColumnName("description").HasMaxLength(300);
        builder.Property(e => e.Category).HasColumnName("category").HasMaxLength(CustomCategory.MaxLength);
        builder.Property(e => e.Cents).HasColumnName("cents");
        builder.Property(e => e.Included).HasColumnName("included").HasDefaultValue(false);
        builder.Property(e => e.Shared).HasColumnName("shared").HasDefaultValue(false);
        builder.Property(e => e.Origin).HasColumnName("origin").HasMaxLength(30);
        builder.Property(e => e.AccountId).HasColumnName("account_id");
        builder.Property(e => e.CardId).HasColumnName("card_id");
        builder.Property(e => e.ExternalId).HasColumnName("external_id").HasMaxLength(200);

        builder.HasOne<User>().WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<Account>().WithMany().HasForeignKey(e => e.AccountId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<Card>().WithMany().HasForeignKey(e => e.CardId).OnDelete(DeleteBehavior.SetNull);
        builder.HasIndex(e => new { e.UserId, e.Date }).HasDatabaseName("by_user_date");
        builder.HasIndex(e => new { e.AccountId, e.ExternalId }).HasDatabaseName("bank_entry").IsUnique()
            .HasFilter("[external_id] IS NOT NULL");
    }
}
