using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Product;

namespace InsurancePlatform.Persistence.Configurations.Product;

public class BenefitOptionConfiguration : IEntityTypeConfiguration<BenefitOption>
{
    public void Configure(EntityTypeBuilder<BenefitOption> builder)
    {
        builder.ToTable("BENEFIT_OPTIONS");

        builder.HasKey(bo => bo.Id);

        builder.Property(bo => bo.Code)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(bo => bo.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(bo => bo.Cost)
            .HasPrecision(18, 2);

        builder.HasIndex(bo => bo.ProductFOBId);
    }
}
