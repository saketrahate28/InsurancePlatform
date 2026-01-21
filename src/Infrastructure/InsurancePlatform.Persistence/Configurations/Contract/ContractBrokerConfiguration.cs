using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Contract;

namespace InsurancePlatform.Persistence.Configurations.Contract;

public class ContractBrokerConfiguration : IEntityTypeConfiguration<ContractBroker>
{
    public void Configure(EntityTypeBuilder<ContractBroker> builder)
    {
        builder.ToTable("CONTRACT_BROKERS");

        builder.HasKey(cb => cb.Id);

        builder.Property(cb => cb.CommissionRate)
            .HasPrecision(5, 2);

        builder.HasIndex(cb => cb.ContractId)
            .IsUnique();

        builder.HasIndex(cb => cb.BrokerId);
    }
}
