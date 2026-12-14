using GestorPersonal.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorPersonal.Data.Configurations;

internal sealed class ExpenseReceiptConfiguration : IEntityTypeConfiguration<ExpenseReceipt>
{
    public void Configure(EntityTypeBuilder<ExpenseReceipt> b)
    {
        b.ToTable("expense_receipts", "dbo", table => table.HasCheckConstraint("CK_expense_receipt_source",
            "([url] IS NOT NULL AND [content] IS NULL AND [content_type] IS NULL AND [size_bytes] = 0) OR " +
            "([url] IS NULL AND [content] IS NOT NULL AND [content_type] IS NOT NULL AND [size_bytes] BETWEEN 1 AND 8388608)"));
        b.Property(x => x.Id).HasColumnName("id");
        b.Property(x => x.ExpenseId).HasColumnName("expense_id");
        b.Property(x => x.Name).HasColumnName("name").HasMaxLength(180);
        b.Property(x => x.Url).HasColumnName("url").HasMaxLength(2048);
        b.Property(x => x.ContentType).HasColumnName("content_type").HasMaxLength(40);
        b.Property(x => x.Content).HasColumnName("content");
        b.Property(x => x.Size).HasColumnName("size_bytes");
        b.HasOne<Expense>().WithMany(x => x.Receipts).HasForeignKey(x => x.ExpenseId).OnDelete(DeleteBehavior.Cascade);
    }
}
