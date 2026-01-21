using InsurancePlatform.Domain.Common;

namespace InsurancePlatform.Domain.Entities.Configuration;

/// <summary>
/// FOB (Family of Benefits) - Master data for benefit categories
/// Examples: IP (In-Patient), OP (Out-Patient), MAT (Maternity), DEN (Dental), OPT (Optical)
/// </summary>
public class FOB : BaseEntity
{
    public string FobCode { get; set; } = string.Empty;
    public string FobName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }

    // Navigation properties - Referenced by Product module
    // public ICollection<ProductFOB> ProductFOBs { get; set; } = new List<ProductFOB>();
}
