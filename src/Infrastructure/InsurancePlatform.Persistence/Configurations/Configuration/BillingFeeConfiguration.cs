using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Configuration;
using InsurancePlatform.Domain.Enums.Configuration;

namespace InsurancePlatform.Persistence.Configurations.Configuration;

public class BillingFeeConfiguration : IEntityTypeConfiguration<BillingFee>
{
    public void Configure(EntityTypeBuilder<BillingFee> builder)
    {
        builder.ToTable("BILLING_FEES");

        builder.HasKey(bf => bf.Id);

        builder.Property(bf => bf.FeeName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(bf => bf.CalculationType)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(bf => bf.FeeValue)
            .HasPrecision(18, 2);

        builder.HasIndex(bf => bf.CountryId);
        builder.HasIndex(bf => bf.OrganizationId);
        builder.HasIndex(bf => bf.CurrencyId);
    }
}
