using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Contract;

namespace InsurancePlatform.Persistence.Configurations.Contract;

public class MemberPremiumEndorsementConfiguration : IEntityTypeConfiguration<MemberPremiumEndorsement>
{
    public void Configure(EntityTypeBuilder<MemberPremiumEndorsement> builder)
    {
        builder.ToTable("MEMBER_PREMIUM_ENDORSEMENTS");

        builder.HasKey(mpe => mpe.Id);

        builder.Property(mpe => mpe.ProductPremium)
            .HasPrecision(18, 2);

        builder.Property(mpe => mpe.OverPremiumAmount)
            .HasPrecision(18, 2);

        builder.Property(mpe => mpe.TotalPremiumAmount)
            .HasPrecision(18, 2);

        builder.HasIndex(mpe => mpe.EndorsementId)
            .IsUnique();

        builder.HasIndex(mpe => mpe.MemberId);
        builder.HasIndex(mpe => mpe.ProductId);
        builder.HasIndex(mpe => mpe.FobId);
    }
}
