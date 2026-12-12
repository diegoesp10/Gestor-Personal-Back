using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorPersonal.Data.Configurations;

internal sealed class SeedMarkerConfiguration : IEntityTypeConfiguration<SeedMarker>
{
    public void Configure(EntityTypeBuilder<SeedMarker> builder)
    {
        builder.ToTable("metadata", "dbo");
        builder.HasKey(m => m.SeedKey);
        builder.Property(m => m.SeedKey).HasColumnName("seed_key").HasColumnType("varchar(50)");
    }
}
