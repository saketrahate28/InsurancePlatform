using InsurancePlatform.Domain.Common;

namespace InsurancePlatform.Domain.Entities.Contract;

public class MembersEndorsement : BaseEntity
{
    public int EndorsementId { get; set; }
    public int MemberId { get; set; }
    public int ContractId { get; set; }
    public int ContractCategoryId { get; set; }
    
    // Navigation properties
    public Endorsement Endorsement { get; set; } = null!;
    public MemberPremiumEndorsement? PremiumEndorsement { get; set; }
}
