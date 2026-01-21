using InsurancePlatform.Domain.Common;
using InsurancePlatform.Domain.Enums.Member;
using InsurancePlatform.Domain.Enums.Product;
using InsurancePlatform.Domain.Entities.Configuration;

namespace InsurancePlatform.Domain.Entities.Member;

public class Member : AuditableEntity
{
    public string EmployeeId { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public Nationality Nationality { get; set; }
    public Gender Gender { get; set; }
    public MaritalStatus MaritalStatus { get; set; }
    public bool IsActive { get; set; }
    public DependentRelationshipType DependentRelationshipType { get; set; }
    public int? PrimaryMemberId { get; set; }
    public Designation Designation { get; set; }
    
    // Navigation properties
    public Member? PrimaryMember { get; set; }
    public ICollection<Member> Dependents { get; set; } = new List<Member>();
    public ICollection<MemberAddress> Addresses { get; set; } = new List<MemberAddress>();
    public MemberContact? Contact { get; set; }
    public ICollection<MemberIdentity> Identities { get; set; } = new List<MemberIdentity>();
    public ICollection<MemberOverPremium> OverPremiums { get; set; } = new List<MemberOverPremium>();
}
