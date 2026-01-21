using InsurancePlatform.Domain.Common;
using InsurancePlatform.Domain.Enums.Member;

namespace InsurancePlatform.Domain.Entities.Member;

public class MemberContact : BaseEntity
{
    public int MemberId { get; set; }
    public CountryCallingCode CountryCallingCode { get; set; }
    public long PhoneNumber { get; set; }
    public string Email { get; set; } = string.Empty;
    public long EmergencyContact { get; set; }
    
    // Navigation properties
    public Member Member { get; set; } = null!;
}
