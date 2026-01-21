using InsurancePlatform.Domain.Common;
using InsurancePlatform.Domain.Enums.Contract;

namespace InsurancePlatform.Domain.Entities.Contract;

public class Contract : BaseEntity
{
    public string ContractNumber { get; set; } = string.Empty;
    public string ContractName { get; set; } = string.Empty;
    public DateTime EffectiveDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public ContractStatus Status { get; set; }
    public int CountryId { get; set; }
    public int CurrencyId { get; set; }
    public int? MasterContractId { get; set; }
    
    // Navigation properties
    public Contract? MasterContract { get; set; }
    public ICollection<Contract> SubContracts { get; set; } = new List<Contract>();
    public ICollection<ContractCategory> Categories { get; set; } = new List<ContractCategory>();
    public ContractBroker? ContractBroker { get; set; }
    public ICollection<ContractMemberEnrollment> Enrollments { get; set; } = new List<ContractMemberEnrollment>();
    public ICollection<Endorsement> Endorsements { get; set; } = new List<Endorsement>();
}
