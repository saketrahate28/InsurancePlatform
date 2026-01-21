using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Member;

namespace InsurancePlatform.Persistence.Configurations.Member;

public class BrokerInfoConfiguration : IEntityTypeConfiguration<BrokerInfo>
{
    public void Configure(EntityTypeBuilder<BrokerInfo> builder)
    {
        builder.ToTable("BROKER_INFOS");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.BrokerName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(b => b.OrganisationName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(b => b.Email)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(b => b.Address)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(b => b.OrganisationEmail)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(b => b.LicenseNumber)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(b => b.IssuedBy)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(b => b.LicenseNumber)
            .IsUnique();

        builder.HasIndex(b => b.Email);
        builder.HasIndex(b => b.IsActive);
    }
}
