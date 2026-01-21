using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Contract;

namespace InsurancePlatform.Persistence.Configurations.Contract;

public class ContractConfiguration : IEntityTypeConfiguration<Domain.Entities.Contract.Contract>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Contract.Contract> builder)
    {
        builder.ToTable("CONTRACTS");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.ContractNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(c => c.ContractName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.Status)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(c => c.ContractNumber)
            .IsUnique();

        builder.HasIndex(c => c.MasterContractId);
        builder.HasIndex(c => c.CountryId);
        builder.HasIndex(c => c.CurrencyId);

        // Self-referencing relationship
        builder.HasOne(c => c.MasterContract)
            .WithMany(c => c.SubContracts)
            .HasForeignKey(c => c.MasterContractId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relationships
        builder.HasMany(c => c.Categories)
            .WithOne(cc => cc.MasterContract)
            .HasForeignKey(cc => cc.MasterContractId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(c => c.ContractBroker)
            .WithOne(cb => cb.Contract)
            .HasForeignKey<ContractBroker>(cb => cb.ContractId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.Enrollments)
            .WithOne(e => e.Contract)
            .HasForeignKey(e => e.ContractId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.Endorsements)
            .WithOne(e => e.Contract)
            .HasForeignKey(e => e.ContractId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
