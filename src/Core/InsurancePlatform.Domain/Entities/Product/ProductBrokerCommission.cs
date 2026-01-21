using InsurancePlatform.Domain.Common;
using InsurancePlatform.Domain.Entities.Member;

namespace InsurancePlatform.Domain.Entities.Product;

public class ProductBrokerCommission : BaseEntity
{
    public int ProductId { get; set; }
    public int BrokerId { get; set; } // FK to BrokerInfo (Member module)
    public decimal CommissionPct { get; set; }
    public bool IsActive { get; set; }

    // Navigation properties
    public Product Product { get; set; } = null!;
    public BrokerInfo Broker { get; set; } = null!;
}
