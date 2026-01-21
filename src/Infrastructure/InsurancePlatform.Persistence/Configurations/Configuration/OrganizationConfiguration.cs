using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Configuration;

namespace InsurancePlatform.Persistence.Configurations.Configuration;

public class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
{
    public void Configure(EntityTypeBuilder<Organization> builder)
    {
        builder.ToTable("ORGANIZATIONS");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.OrganizationCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(o => o.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(o => o.Type)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(o => o.OrganizationCode)
            .IsUnique();

        builder.HasIndex(o => o.CountryId);
    }
}
