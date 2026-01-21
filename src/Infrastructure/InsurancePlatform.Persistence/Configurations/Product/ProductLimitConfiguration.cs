using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Product;

namespace InsurancePlatform.Persistence.Configurations.Product;

public class ProductLimitConfiguration : IEntityTypeConfiguration<ProductLimit>
{
    public void Configure(EntityTypeBuilder<ProductLimit> builder)
    {
        builder.ToTable("PRODUCT_LIMITS");

        builder.HasKey(pl => pl.Id);

        builder.Property(pl => pl.AnnualLimit)
            .HasPrecision(18, 2);

        builder.Property(pl => pl.RoomRentLimit)
            .HasPrecision(18, 2);

        builder.HasIndex(pl => pl.ProductId)
            .IsUnique(); // 1:1 relationship
    }
}
