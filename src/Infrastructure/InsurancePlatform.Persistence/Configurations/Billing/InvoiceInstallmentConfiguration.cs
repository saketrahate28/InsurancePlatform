using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Billing;

namespace InsurancePlatform.Persistence.Configurations.Billing;

public class InvoiceInstallmentConfiguration : IEntityTypeConfiguration<InvoiceInstallment>
{
    public void Configure(EntityTypeBuilder<InvoiceInstallment> builder)
    {
        builder.ToTable("INVOICE_INSTALLMENTS");

        builder.HasKey(ii => ii.Id);

        builder.Property(ii => ii.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(ii => ii.UpdatedBy)
            .HasMaxLength(100);

        builder.HasIndex(ii => ii.InvoiceId);
        builder.HasIndex(ii => ii.BillingInstallmentId);
    }
}
