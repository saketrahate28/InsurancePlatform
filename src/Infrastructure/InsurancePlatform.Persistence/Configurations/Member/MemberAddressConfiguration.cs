using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Member;

namespace InsurancePlatform.Persistence.Configurations.Member;

public class MemberAddressConfiguration : IEntityTypeConfiguration<MemberAddress>
{
    public void Configure(EntityTypeBuilder<MemberAddress> builder)
    {
        builder.ToTable("MEMBER_ADDRESSES");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.WorkLocation)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(a => a.StateName)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(a => a.PostalCode)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(a => a.AddressType)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(a => a.AddressLine1)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(a => a.AddressLine2)
            .HasMaxLength(500);

        builder.Property(a => a.AddressLine3)
            .HasMaxLength(500);

        builder.HasIndex(a => a.MemberId);
    }
}
