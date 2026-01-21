using InsurancePlatform.Domain.Common;
using InsurancePlatform.Domain.Enums.Product;

namespace InsurancePlatform.Domain.Entities.Product;

public class Product : BaseEntity, ISoftDeletable
{
    public string Name { get; set; } = string.Empty;
    public int CountryId { get; set; }
    public int CurrencyId { get; set; }
    public bool IsActive { get; set; }
    public ProductStatus Status { get; set; } = ProductStatus.Draft;
    
    // Soft delete
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string? DeletedBy { get; set; }

    // Navigation properties
    public ProductLimit? ProductLimit { get; set; }
    public ICollection<ProductFOB> ProductFOBs { get; set; } = new List<ProductFOB>();
    public ICollection<ProductBrokerCommission> ProductBrokerCommissions { get; set; } = new List<ProductBrokerCommission>();

    // Business methods
    public void Activate()
    {
        Status = ProductStatus.Active;
        IsActive = true;
    }

    public void Deactivate()
    {
        Status = ProductStatus.Inactive;
        IsActive = false;
    }
}
