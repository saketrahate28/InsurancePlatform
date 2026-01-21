using InsurancePlatform.Domain.Common;

namespace InsurancePlatform.Domain.Entities.Billing;

public class InvoiceInstallment : AuditableEntity
{
    public int InvoiceId { get; set; }
    public int BillingInstallmentId { get; set; }
    
    // Navigation properties
    public Invoice Invoice { get; set; } = null!;
    public BillingInstallment BillingInstallment { get; set; } = null!;
}
