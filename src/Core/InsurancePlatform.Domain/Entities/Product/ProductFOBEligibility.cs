using InsurancePlatform.Domain.Common;
using InsurancePlatform.Domain.Enums.Product;

namespace InsurancePlatform.Domain.Entities.Product;

public class ProductFOBEligibility : BaseEntity
{
    public int ProductFOBId { get; set; }
    public Gender Gender { get; set; }
    public Parity Parity { get; set; }
    public bool IsEligible { get; set; }

    // Navigation properties
    public ProductFOB ProductFOB { get; set; } = null!;
}
