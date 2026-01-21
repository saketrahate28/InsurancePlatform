using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Product;
using InsurancePlatform.Domain.Enums.Product;

namespace InsurancePlatform.Persistence.Configurations.Product;

public class ProductConfiguration : IEntityTypeConfiguration<Domain.Entities.Product.Product>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Product.Product> builder)
    {
        builder.ToTable("PRODUCTS");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Status)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        // Soft delete properties
        builder.Property(p => p.IsDeleted)
            .HasDefaultValue(false);

        builder.HasIndex(p => p.CountryId);
        builder.HasIndex(p => p.CurrencyId);
        builder.HasIndex(p => p.IsActive);
        builder.HasIndex(p => p.Status);

        // Relationships
        builder.HasOne(p => p.ProductLimit)
            .WithOne(pl => pl.Product)
            .HasForeignKey<ProductLimit>(pl => pl.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.ProductFOBs)
            .WithOne(pf => pf.Product)
            .HasForeignKey(pf => pf.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.ProductBrokerCommissions)
            .WithOne(pbc => pbc.Product)
            .HasForeignKey(pbc => pbc.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
