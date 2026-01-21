using InsurancePlatform.Domain.Common;

namespace InsurancePlatform.Domain.Entities.Product;

public class ProductFOB : BaseEntity
{
    public int ProductId { get; set; }
    public int FobId { get; set; }

    // Navigation properties
    public Product Product { get; set; } = null!;
    // public FOB FOB { get; set; } = null!; // From Configuration module
    public ICollection<BenefitOption> BenefitOptions { get; set; } = new List<BenefitOption>();
    public ICollection<ProductFOBEligibility> Eligibilities { get; set; } = new List<ProductFOBEligibility>();
    public ICollection<ProductFOBRate> Rates { get; set; } = new List<ProductFOBRate>();
}
