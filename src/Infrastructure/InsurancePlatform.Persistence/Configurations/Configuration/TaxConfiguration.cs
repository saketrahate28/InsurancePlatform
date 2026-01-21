using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Configuration;

namespace InsurancePlatform.Persistence.Configurations.Configuration;

public class TaxConfiguration : IEntityTypeConfiguration<Tax>
{
    public void Configure(EntityTypeBuilder<Tax> builder)
    {
        builder.ToTable("TAXES");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.TaxType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(t => t.TaxValue)
            .HasPrecision(5, 2);

        builder.HasIndex(t => t.CountryId);
    }
}
