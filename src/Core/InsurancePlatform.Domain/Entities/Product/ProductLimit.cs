using InsurancePlatform.Domain.Common;

namespace InsurancePlatform.Domain.Entities.Product;

public class ProductLimit : BaseEntity
{
    public int ProductId { get; set; }
    public int ClaimsLimit { get; set; }
    public decimal AnnualLimit { get; set; }
    public decimal RoomRentLimit { get; set; }

    // Navigation properties
    public Product Product { get; set; } = null!;
}
