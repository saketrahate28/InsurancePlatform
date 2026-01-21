using InsurancePlatform.Domain.Common;

namespace InsurancePlatform.Domain.Entities.Configuration;

public class Country : BaseEntity
{
    public string CountryCode { get; set; } = string.Empty;
    public string CountryName { get; set; } = string.Empty;

    // Navigation properties
    public ICollection<Currency> Currencies { get; set; } = new List<Currency>();
    public ICollection<Tax> Taxes { get; set; } = new List<Tax>();
    public ICollection<Organization> Organizations { get; set; } = new List<Organization>();
    public ICollection<BillingFee> BillingFees { get; set; } = new List<BillingFee>();
}
