using InsurancePlatform.Domain.Common;

namespace InsurancePlatform.Domain.Entities.Member;

public class BrokerInfo : BaseEntity
{
    public string BrokerName { get; set; } = string.Empty;
    public string OrganisationName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public long ContactNumber { get; set; }
    public string Address { get; set; } = string.Empty;
    public long OrganisationContactNumber { get; set; }
    public string OrganisationEmail { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public string IssuedBy { get; set; } = string.Empty;
    public DateTime LicenseExpiryDate { get; set; }
    public bool IsActive { get; set; }
}
