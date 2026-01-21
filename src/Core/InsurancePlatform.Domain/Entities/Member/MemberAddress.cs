using InsurancePlatform.Domain.Common;
using InsurancePlatform.Domain.Enums.Member;

namespace InsurancePlatform.Domain.Entities.Member;

public class MemberAddress : BaseEntity
{
    public int MemberId { get; set; }
    public WorkLocation WorkLocation { get; set; }
    public StateName StateName { get; set; }
    public string PostalCode { get; set; } = string.Empty;
    public AddressType AddressType { get; set; }
    public string AddressLine1 { get; set; } = string.Empty;
    public string? AddressLine2 { get; set; }
    public string? AddressLine3 { get; set; }
    
    // Navigation properties
    public Member Member { get; set; } = null!;
}
