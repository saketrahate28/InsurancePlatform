using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Product;

namespace InsurancePlatform.Persistence.Configurations.Product;

public class ProductFOBConfiguration : IEntityTypeConfiguration<ProductFOB>
{
    public void Configure(EntityTypeBuilder<ProductFOB> builder)
    {
        builder.ToTable("PRODUCT_FOBS");

        builder.HasKey(pf => pf.Id);

        builder.HasIndex(pf => pf.ProductId);
        builder.HasIndex(pf => pf.FobId);

        // Unique constraint: A product cannot have duplicate FOBs
        builder.HasIndex(pf => new { pf.ProductId, pf.FobId })
            .IsUnique();

        // Relationships
        builder.HasMany(pf => pf.BenefitOptions)
            .WithOne(bo => bo.ProductFOB)
            .HasForeignKey(bo => bo.ProductFOBId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(pf => pf.Eligibilities)
            .WithOne(e => e.ProductFOB)
            .HasForeignKey(e => e.ProductFOBId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(pf => pf.Rates)
            .WithOne(r => r.ProductFOB)
            .HasForeignKey(r => r.ProductFOBId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
