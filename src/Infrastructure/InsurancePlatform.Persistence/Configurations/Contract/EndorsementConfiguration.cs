using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Contract;

namespace InsurancePlatform.Persistence.Configurations.Contract;

public class EndorsementConfiguration : IEntityTypeConfiguration<Endorsement>
{
    public void Configure(EntityTypeBuilder<Endorsement> builder)
    {
        builder.ToTable("ENDORSEMENTS");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.EndorsementType)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(e => e.Status)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(e => e.ContractId);
        builder.HasIndex(e => e.IsActive);

        // Relationships
        builder.HasMany(e => e.MembersEndorsements)
            .WithOne(me => me.Endorsement)
            .HasForeignKey(me => me.EndorsementId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
