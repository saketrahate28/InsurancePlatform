using InsurancePlatform.Domain.Common;
using InsurancePlatform.Domain.Enums.Member;

namespace InsurancePlatform.Domain.Entities.Member;

public class MemberIdentity : BaseEntity
{
    public int MemberId { get; set; }
    public IdentityType IdentityType { get; set; }
    public string IdentityValue { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public bool IsVerified { get; set; }
    
    // Navigation properties
    public Member Member { get; set; } = null!;
}
