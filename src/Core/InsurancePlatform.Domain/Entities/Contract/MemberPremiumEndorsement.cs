using InsurancePlatform.Domain.Common;

namespace InsurancePlatform.Domain.Entities.Contract;

public class MemberPremiumEndorsement : BaseEntity
{
    public int EndorsementId { get; set; }
    public int MemberId { get; set; }
    public int ProductId { get; set; }
    public int FobId { get; set; }
    public decimal ProductPremium { get; set; }
    public decimal OverPremiumAmount { get; set; }
    public decimal TotalPremiumAmount { get; set; }
    
    // Navigation properties
    public MembersEndorsement MembersEndorsement { get; set; } = null!;
}
