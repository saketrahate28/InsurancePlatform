using InsurancePlatform.Domain.Common;

namespace InsurancePlatform.Domain.Entities.Product;

public class BenefitOption : BaseEntity
{
    public int ProductFOBId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Cost { get; set; }

    // Navigation properties
    public ProductFOB ProductFOB { get; set; } = null!;
}
