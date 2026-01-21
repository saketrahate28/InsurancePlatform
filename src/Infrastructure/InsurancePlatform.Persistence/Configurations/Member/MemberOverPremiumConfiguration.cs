using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Member;

namespace InsurancePlatform.Persistence.Configurations.Member;

public class MemberOverPremiumConfiguration : IEntityTypeConfiguration<MemberOverPremium>
{
    public void Configure(EntityTypeBuilder<MemberOverPremium> builder)
    {
        builder.ToTable("MEMBER_OVER_PREMIUMS");

        builder.HasKey(op => op.Id);

        builder.Property(op => op.Reason)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(op => op.ValueInPercent)
            .HasPrecision(5, 2);

        builder.Property(op => op.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(op => op.UpdatedBy)
            .HasMaxLength(100);

        builder.HasIndex(op => op.MemberId);
        builder.HasIndex(op => op.FobId);
        builder.HasIndex(op => op.IsActive);
    }
}
