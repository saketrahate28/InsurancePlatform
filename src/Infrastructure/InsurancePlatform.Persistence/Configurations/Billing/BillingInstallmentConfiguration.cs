using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Billing;

namespace InsurancePlatform.Persistence.Configurations.Billing;

public class BillingInstallmentConfiguration : IEntityTypeConfiguration<BillingInstallment>
{
    public void Configure(EntityTypeBuilder<BillingInstallment> builder)
    {
        builder.ToTable("BILLING_INSTALLMENTS");

        builder.HasKey(bi => bi.Id);

        builder.Property(bi => bi.InstallmentType)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(bi => bi.Amount)
            .HasPrecision(18, 2);

        builder.Property(bi => bi.Tax)
            .HasPrecision(18, 2);

        builder.Property(bi => bi.Status)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(bi => bi.Type)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(bi => bi.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(bi => bi.UpdatedBy)
            .HasMaxLength(100);

        builder.HasIndex(bi => bi.BillingAccountId);
        builder.HasIndex(bi => bi.EndorsementId);
        builder.HasIndex(bi => bi.ContractId);
        builder.HasIndex(bi => bi.MemberId);
        builder.HasIndex(bi => bi.ProductId);

        // Relationships
        builder.HasMany(bi => bi.InvoiceInstallments)
            .WithOne(ii => ii.BillingInstallment)
            .HasForeignKey(ii => ii.BillingInstallmentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
