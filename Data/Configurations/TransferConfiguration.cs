using GestorPersonal.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorPersonal.Data.Configurations;

internal sealed class TransferConfiguration : IEntityTypeConfiguration<Transfer>
{
    public void Configure(EntityTypeBuilder<Transfer> builder)
    {
        builder.ToTable("transfers", "dbo", table =>
        {
            table.HasCheckConstraint("CK_transfers_cents", "[cents] > 0");
            // Al menos una cuenta es de la aplicación, y nunca son la misma.
            table.HasCheckConstraint("CK_transfers_accounts",
                "([from_account_id] IS NOT NULL OR [to_account_id] IS NOT NULL) AND ([from_account_id] IS NULL OR [to_account_id] IS NULL OR [from_account_id] <> [to_account_id])");
        });
        builder.Property(t => t.Id).HasColumnName("id");
        builder.Property(t => t.UserId).HasColumnName("user_id");
        builder.Property(t => t.Date).HasColumnName("date");
        builder.Property(t => t.Cents).HasColumnName("cents");
        builder.Property(t => t.Description).HasColumnName("description").HasMaxLength(300);
        builder.Property(t => t.FromAccountId).HasColumnName("from_account_id");
        builder.Property(t => t.ToAccountId).HasColumnName("to_account_id");
        builder.HasOne<User>().WithMany().HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<Account>().WithMany().HasForeignKey(t => t.FromAccountId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<Account>().WithMany().HasForeignKey(t => t.ToAccountId).OnDelete(DeleteBehavior.NoAction);
        builder.HasIndex(t => new { t.UserId, t.Date }).HasDatabaseName("transfers_by_user_date");
    }
}
