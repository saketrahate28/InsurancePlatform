using InsurancePlatform.Domain.Common;
using InsurancePlatform.Domain.Enums.Product;

namespace InsurancePlatform.Domain.Entities.Product;

public class ProductFOBRate : BaseEntity
{
    public int ProductFOBId { get; set; }
    public int AgeMin { get; set; }
    public int AgeMax { get; set; }
    public Gender Gender { get; set; }
    public Parity Parity { get; set; }
    public decimal Amount { get; set; }

    // Navigation properties
    public ProductFOB ProductFOB { get; set; } = null!;
}
