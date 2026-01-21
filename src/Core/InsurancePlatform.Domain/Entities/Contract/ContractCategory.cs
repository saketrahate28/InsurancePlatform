using InsurancePlatform.Domain.Common;

namespace InsurancePlatform.Domain.Entities.Contract;

public class ContractCategory : BaseEntity
{
    public int MasterContractId { get; set; }
    public string CategoryCode { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    
    // Navigation properties
    public Contract MasterContract { get; set; } = null!;
    public ICollection<ContractMemberEnrollment> Enrollments { get; set; } = new List<ContractMemberEnrollment>();
}
