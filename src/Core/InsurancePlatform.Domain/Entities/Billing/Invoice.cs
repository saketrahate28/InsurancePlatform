using InsurancePlatform.Domain.Common;
using InsurancePlatform.Domain.Enums.Billing;

namespace InsurancePlatform.Domain.Entities.Billing;

public class Invoice : AuditableEntity
{
    public int BillingAccountId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal Tax { get; set; }
    public InvoiceStatus Status { get; set; }
    public DateTime? CancelledOn { get; set; }
    public string? CancelledReason { get; set; }
    
    // Navigation properties
    public BillingAccount BillingAccount { get; set; } = null!;
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public ICollection<InvoiceInstallment> InvoiceInstallments { get; set; } = new List<InvoiceInstallment>();
}
