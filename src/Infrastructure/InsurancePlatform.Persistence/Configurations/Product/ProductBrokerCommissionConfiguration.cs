using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Product;

namespace InsurancePlatform.Persistence.Configurations.Product;

public class ProductBrokerCommissionConfiguration : IEntityTypeConfiguration<ProductBrokerCommission>
{
    public void Configure(EntityTypeBuilder<ProductBrokerCommission> builder)
    {
        builder.ToTable("PRODUCT_BROKER_COMMISSIONS");

        builder.HasKey(pbc => pbc.Id);

        builder.Property(pbc => pbc.CommissionPct)
            .HasPrecision(5, 2);

        builder.HasIndex(pbc => pbc.ProductId);
        builder.HasIndex(pbc => pbc.BrokerId);
        builder.HasIndex(pbc => pbc.IsActive);

        // FK relationship to BrokerInfo (Member module)
        builder.HasOne(pbc => pbc.Broker)
            .WithMany()
            .HasForeignKey(pbc => pbc.BrokerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Note: BrokerId is int FK to BrokerInfo (Member module)
        // The actual FK constraint will be added when Member module is implemented
    }
}
