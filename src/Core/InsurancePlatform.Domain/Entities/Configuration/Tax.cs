using InsurancePlatform.Domain.Common;

namespace InsurancePlatform.Domain.Entities.Configuration;

public class Tax : BaseEntity
{
    public int CountryId { get; set; }
    public string TaxType { get; set; } = string.Empty; // VAT, GST
    public decimal TaxValue { get; set; }

    // Navigation properties
    public Country Country { get; set; } = null!;
}
