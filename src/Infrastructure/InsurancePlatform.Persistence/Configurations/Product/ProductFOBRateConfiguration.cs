using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Product;

namespace InsurancePlatform.Persistence.Configurations.Product;

public class ProductFOBRateConfiguration : IEntityTypeConfiguration<ProductFOBRate>
{
    public void Configure(EntityTypeBuilder<ProductFOBRate> builder)
    {
        builder.ToTable("PRODUCT_FOB_RATES");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Gender)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(r => r.Parity)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(r => r.Amount)
            .HasPrecision(18, 2);

        // Check constraint: AgeMin must be less than AgeMax
        builder.HasCheckConstraint("CK_ProductFOBRate_AgeRange", "age_min < age_max");

        builder.HasIndex(r => r.ProductFOBId);
    }
}
