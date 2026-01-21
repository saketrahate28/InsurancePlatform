using InsurancePlatform.Domain.Common;
using InsurancePlatform.Domain.Enums.Contract;

namespace InsurancePlatform.Domain.Entities.Contract;

public class Endorsement : BaseEntity
{
    public int ContractId { get; set; }
    public EndorsementType EndorsementType { get; set; }
    public DateTime EffectiveDate { get; set; }
    public EndorsementStatus Status { get; set; }
    public bool IsActive { get; set; }
    
    // Navigation properties
    public Contract Contract { get; set; } = null!;
    public ICollection<MembersEndorsement> MembersEndorsements { get; set; } = new List<MembersEndorsement>();
}
