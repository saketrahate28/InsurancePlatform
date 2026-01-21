using InsurancePlatform.Domain.Common;

namespace InsurancePlatform.Domain.Entities.Configuration;

public class Currency : BaseEntity
{
    public int CountryId { get; set; }
    public string CurrencyCode { get; set; } = string.Empty;
    public string CurrencyName { get; set; } = string.Empty;

    // Navigation properties
    public Country Country { get; set; } = null!;
    public ICollection<BillingFee> BillingFees { get; set; } = new List<BillingFee>();
}
