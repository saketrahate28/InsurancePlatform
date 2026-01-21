using InsurancePlatform.Domain.Common;
using InsurancePlatform.Domain.Enums.Configuration;

namespace InsurancePlatform.Domain.Entities.Configuration;

public class BillingFee : BaseEntity
{
    public string FeeName { get; set; } = string.Empty;
    public CalculationType CalculationType { get; set; }
    public decimal FeeValue { get; set; }
    public int CountryId { get; set; }
    public int OrganizationId { get; set; }
    public int CurrencyId { get; set; }
    public DateTime EffectiveFrom { get; set; }
    public DateTime EffectiveTo { get; set; }
    public bool IsActive { get; set; }

    // Navigation properties
    public Country Country { get; set; } = null!;
    public Organization Organization { get; set; } = null!;
    public Currency Currency { get; set; } = null!;
}
