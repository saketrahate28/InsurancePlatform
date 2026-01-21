using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Product;

namespace InsurancePlatform.Persistence.Configurations.Product;

public class ProductFOBEligibilityConfiguration : IEntityTypeConfiguration<ProductFOBEligibility>
{
    public void Configure(EntityTypeBuilder<ProductFOBEligibility> builder)
    {
        builder.ToTable("PRODUCT_FOB_ELIGIBILITIES");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Gender)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(e => e.Parity)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(e => e.ProductFOBId);
    }
}
