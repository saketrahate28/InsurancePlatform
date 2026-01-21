using InsurancePlatform.Domain.Common;

namespace InsurancePlatform.Domain.Entities.Contract;

public class ContractBroker : BaseEntity
{
    public int BrokerId { get; set; }
    public int ContractId { get; set; }
    public decimal CommissionRate { get; set; }
    public bool IsActive { get; set; }
    
    // Navigation properties
    public Contract Contract { get; set; } = null!;
}
