using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Configuration;

namespace InsurancePlatform.Persistence.Configurations.Configuration;

public class FOBConfiguration : IEntityTypeConfiguration<FOB>
{
    public void Configure(EntityTypeBuilder<FOB> builder)
    {
        builder.ToTable("FOBS");

        builder.HasKey(f => f.Id);

        builder.Property(f => f.FobCode)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(f => f.FobName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(f => f.Description)
            .HasMaxLength(500);

        builder.HasIndex(f => f.FobCode)
            .IsUnique();

        builder.HasIndex(f => f.IsActive);
    }
}
