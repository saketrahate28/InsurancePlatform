using InsurancePlatform.Domain.Common;

namespace InsurancePlatform.Domain.Entities.Configuration;

public class Organization : BaseEntity
{
    public string OrganizationCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int CountryId { get; set; }
    public bool IsActive { get; set; }

    // Navigation properties
    public Country Country { get; set; } = null!;
    public ICollection<BillingFee> BillingFees { get; set; } = new List<BillingFee>();
}
