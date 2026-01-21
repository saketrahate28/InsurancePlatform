using InsurancePlatform.Domain.Common;
using InsurancePlatform.Domain.Enums.Billing;

namespace InsurancePlatform.Domain.Entities.Billing;

public class Payment : AuditableEntity
{
    public int BillingAccountId { get; set; }
    public int InvoiceId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public PaymentMode Mode { get; set; }
    public string ReferenceNumber { get; set; } = string.Empty;
    public PaymentStatus Status { get; set; }
    public TransactionType Type { get; set; }
    
    // Navigation properties
    public BillingAccount BillingAccount { get; set; } = null!;
    public Invoice Invoice { get; set; } = null!;
}
