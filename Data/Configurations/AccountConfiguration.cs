using GestorPersonal.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorPersonal.Data.Configurations;

internal sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("accounts", "dbo");
        builder.Property(a => a.Id).HasColumnName("id");
        builder.Property(a => a.Provider).HasColumnName("provider").HasMaxLength(80);
        builder.Property(a => a.ExternalId).HasColumnName("external_id").HasMaxLength(200);
        builder.Property(a => a.Name).HasColumnName("name").HasMaxLength(120);
        builder.HasIndex(a => new { a.Provider, a.ExternalId }).IsUnique();
    }
}
