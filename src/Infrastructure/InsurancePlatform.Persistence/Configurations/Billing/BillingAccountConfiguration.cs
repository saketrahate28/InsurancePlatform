using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Billing;

namespace InsurancePlatform.Persistence.Configurations.Billing;

public class BillingAccountConfiguration : IEntityTypeConfiguration<BillingAccount>
{
    public void Configure(EntityTypeBuilder<BillingAccount> builder)
    {
        builder.ToTable("BILLING_ACCOUNTS");

        builder.HasKey(ba => ba.Id);

        builder.Property(ba => ba.AccountNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(ba => ba.BillingAccountType)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(ba => ba.BillingCycle)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(ba => ba.OutstandingAmount)
            .HasPrecision(18, 2);

        builder.Property(ba => ba.TotalBilledAmount)
            .HasPrecision(18, 2);

        builder.Property(ba => ba.Status)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(ba => ba.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(ba => ba.UpdatedBy)
            .HasMaxLength(100);

        builder.HasIndex(ba => ba.AccountNumber)
            .IsUnique();

        builder.HasIndex(ba => ba.MasterContractId);
        builder.HasIndex(ba => ba.ContractId);
        builder.HasIndex(ba => ba.CurrencyId);

        // Relationships
        builder.HasMany(ba => ba.Installments)
            .WithOne(bi => bi.BillingAccount)
            .HasForeignKey(bi => bi.BillingAccountId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(ba => ba.Invoices)
            .WithOne(i => i.BillingAccount)
            .HasForeignKey(i => i.BillingAccountId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(ba => ba.Payments)
            .WithOne(p => p.BillingAccount)
            .HasForeignKey(p => p.BillingAccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
