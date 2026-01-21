using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Member;

namespace InsurancePlatform.Persistence.Configurations.Member;

public class MemberContactConfiguration : IEntityTypeConfiguration<MemberContact>
{
    public void Configure(EntityTypeBuilder<MemberContact> builder)
    {
        builder.ToTable("MEMBER_CONTACTS");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.CountryCallingCode)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(c => c.Email)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(c => c.MemberId)
            .IsUnique();

        builder.HasIndex(c => c.Email);
    }
}
