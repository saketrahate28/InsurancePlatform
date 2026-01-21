using InsurancePlatform.Domain.Common;

namespace InsurancePlatform.Domain.Entities.Member;

public class MemberOverPremium : AuditableEntity
{
    public int MemberId { get; set; }
    public int FobId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public decimal ValueInPercent { get; set; }
    public bool IsActive { get; set; }
    
    // Navigation properties
    public Member Member { get; set; } = null!;
}
