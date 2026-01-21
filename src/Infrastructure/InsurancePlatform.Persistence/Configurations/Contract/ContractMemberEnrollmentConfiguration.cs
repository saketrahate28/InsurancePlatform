using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Contract;

namespace InsurancePlatform.Persistence.Configurations.Contract;

public class ContractMemberEnrollmentConfiguration : IEntityTypeConfiguration<ContractMemberEnrollment>
{
    public void Configure(EntityTypeBuilder<ContractMemberEnrollment> builder)
    {
        builder.ToTable("CONTRACT_MEMBER_ENROLLMENTS");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Status)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(e => e.ContractId);
        builder.HasIndex(e => e.ContractCategoryId);
        builder.HasIndex(e => e.MemberId);
        builder.HasIndex(e => e.LastEndorsementId);
    }
}
