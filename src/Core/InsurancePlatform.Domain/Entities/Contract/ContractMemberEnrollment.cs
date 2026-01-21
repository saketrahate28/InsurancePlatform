using InsurancePlatform.Domain.Common;
using InsurancePlatform.Domain.Enums.Contract;

namespace InsurancePlatform.Domain.Entities.Contract;

public class ContractMemberEnrollment : BaseEntity
{
    public int ContractId { get; set; }
    public int ContractCategoryId { get; set; }
    public int MemberId { get; set; }
    public DateTime EffectiveDate { get; set; }
    public DateTime? CancellationDate { get; set; }
    public int? LastEndorsementId { get; set; }
    public EnrollmentStatus Status { get; set; }
    
    // Navigation properties
    public Contract Contract { get; set; } = null!;
    public ContractCategory Category { get; set; } = null!;
}
