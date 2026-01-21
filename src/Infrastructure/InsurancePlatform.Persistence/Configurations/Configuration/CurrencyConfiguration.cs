using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Configuration;

namespace InsurancePlatform.Persistence.Configurations.Configuration;

public class CurrencyConfiguration : IEntityTypeConfiguration<Currency>
{
    public void Configure(EntityTypeBuilder<Currency> builder)
    {
        builder.ToTable("CURRENCIES");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.CurrencyCode)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(c => c.CurrencyName)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(c => c.CurrencyCode)
            .IsUnique();

        builder.HasIndex(c => c.CountryId);
    }
}
