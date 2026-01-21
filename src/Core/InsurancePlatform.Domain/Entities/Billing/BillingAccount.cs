using InsurancePlatform.Domain.Common;
using InsurancePlatform.Domain.Enums.Billing;

namespace InsurancePlatform.Domain.Entities.Billing;

public class BillingAccount : AuditableEntity
{
    public int MasterContractId { get; set; }
    public int ContractId { get; set; }
    public int CurrencyId { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public BillingAccountType BillingAccountType { get; set; }
    public BillingCycle BillingCycle { get; set; }
    public decimal OutstandingAmount { get; set; }
    public decimal TotalBilledAmount { get; set; }
    public BillingAccountStatus Status { get; set; }
    
    // Navigation properties
    public ICollection<BillingInstallment> Installments { get; set; } = new List<BillingInstallment>();
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
