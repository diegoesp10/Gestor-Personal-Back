using GestorPersonal.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorPersonal.Data.Configurations;

internal sealed class RefuelConfiguration : IEntityTypeConfiguration<Refuel>
{
    public void Configure(EntityTypeBuilder<Refuel> builder)
    {
        builder.ToTable("refuels", "dbo", table =>
            table.HasCheckConstraint("CK_refuels_cents", "[saved_cents] >= 0 AND [earned_cents] >= 0"));
        builder.HasKey(r => r.ExpenseId);
        builder.Property(r => r.ExpenseId).HasColumnName("expense_id").ValueGeneratedNever();
        builder.Property(r => r.Time).HasColumnName("time").HasPrecision(0);
        builder.Property(r => r.Station).HasColumnName("station").HasMaxLength(120);
        builder.Property(r => r.SavedCents).HasColumnName("saved_cents");
        builder.Property(r => r.EarnedCents).HasColumnName("earned_cents");
        builder.HasOne<Expense>().WithOne(e => e.Refuel).HasForeignKey<Refuel>(r => r.ExpenseId).OnDelete(DeleteBehavior.Cascade);
    }
}
