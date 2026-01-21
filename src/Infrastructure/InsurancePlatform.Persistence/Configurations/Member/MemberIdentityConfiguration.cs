using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Member;

namespace InsurancePlatform.Persistence.Configurations.Member;

public class MemberIdentityConfiguration : IEntityTypeConfiguration<MemberIdentity>
{
    public void Configure(EntityTypeBuilder<MemberIdentity> builder)
    {
        builder.ToTable("MEMBER_IDENTITIES");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.IdentityType)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(i => i.IdentityValue)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(i => i.MemberId);
        
        builder.HasIndex(i => new { i.IdentityType, i.IdentityValue })
            .IsUnique();
    }
}
