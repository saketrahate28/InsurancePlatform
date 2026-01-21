using InsurancePlatform.Domain.Common;
using InsurancePlatform.Domain.Enums.Billing;

namespace InsurancePlatform.Domain.Entities.Billing;

public class BillingInstallment : AuditableEntity
{
    public int BillingAccountId { get; set; }
    public int EndorsementId { get; set; }
    public InstallmentType InstallmentType { get; set; }
    public int ContractId { get; set; }
    public int MemberId { get; set; }
    public int ProductId { get; set; }
    public decimal Amount { get; set; }
    public DateTime DueDate { get; set; }
    public InstallmentStatus Status { get; set; }
    public TransactionType Type { get; set; }
    public decimal Tax { get; set; }
    
    // Navigation properties
    public BillingAccount BillingAccount { get; set; } = null!;
    public ICollection<InvoiceInstallment> InvoiceInstallments { get; set; } = new List<InvoiceInstallment>();
}
