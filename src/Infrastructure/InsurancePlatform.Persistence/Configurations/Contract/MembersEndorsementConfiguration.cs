using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Contract;

namespace InsurancePlatform.Persistence.Configurations.Contract;

public class MembersEndorsementConfiguration : IEntityTypeConfiguration<MembersEndorsement>
{
    public void Configure(EntityTypeBuilder<MembersEndorsement> builder)
    {
        builder.ToTable("MEMBERS_ENDORSEMENTS");

        builder.HasKey(me => me.Id);

        builder.HasIndex(me => me.EndorsementId);
        builder.HasIndex(me => me.MemberId);
        builder.HasIndex(me => me.ContractId);
        builder.HasIndex(me => me.ContractCategoryId);

        // 1:1 relationship with MemberPremiumEndorsement
        builder.HasOne(me => me.PremiumEndorsement)
            .WithOne(mpe => mpe.MembersEndorsement)
            .HasForeignKey<MemberPremiumEndorsement>(mpe => mpe.EndorsementId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
