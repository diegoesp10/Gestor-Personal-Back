using GestorPersonal.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorPersonal.Data.Configurations;

internal sealed class IncomeConfiguration : IEntityTypeConfiguration<Income>
{
    public void Configure(EntityTypeBuilder<Income> builder)
    {
        builder.ToTable("incomes", "dbo", table => table.HasCheckConstraint("CK_incomes_cents", "[cents] > 0"));
        builder.Property(i => i.Id).HasColumnName("id");
        builder.Property(i => i.UserId).HasColumnName("user_id");
        builder.Property(i => i.Date).HasColumnName("date");
        builder.Property(i => i.Kind).HasColumnName("kind").HasMaxLength(CustomCategory.MaxLength);
        builder.Property(i => i.Title).HasColumnName("title").HasMaxLength(100);
        builder.Property(i => i.Description).HasColumnName("description").HasMaxLength(300);
        builder.Property(i => i.Cents).HasColumnName("cents");
        builder.Property(i => i.AccountId).HasColumnName("account_id");
        builder.HasOne<User>().WithMany().HasForeignKey(i => i.UserId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<Account>().WithMany().HasForeignKey(i => i.AccountId).OnDelete(DeleteBehavior.NoAction);
        builder.HasIndex(i => new { i.UserId, i.Date }).HasDatabaseName("incomes_by_user_date");
    }
}
