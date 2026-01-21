using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Member;

namespace InsurancePlatform.Persistence.Configurations.Member;

public class MemberConfiguration : IEntityTypeConfiguration<Domain.Entities.Member.Member>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Member.Member> builder)
    {
        builder.ToTable("MEMBERS");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.EmployeeId)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(m => m.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(m => m.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(m => m.Nationality)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(m => m.Gender)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(m => m.MaritalStatus)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(m => m.DependentRelationshipType)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(m => m.Designation)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(m => m.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(m => m.UpdatedBy)
            .HasMaxLength(100);

        builder.HasIndex(m => m.EmployeeId)
            .IsUnique();

        builder.HasIndex(m => m.PrimaryMemberId);
        builder.HasIndex(m => m.IsActive);

        // Self-referencing relationship
        builder.HasOne(m => m.PrimaryMember)
            .WithMany(m => m.Dependents)
            .HasForeignKey(m => m.PrimaryMemberId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relationships
        builder.HasMany(m => m.Addresses)
            .WithOne(a => a.Member)
            .HasForeignKey(a => a.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(m => m.Contact)
            .WithOne(c => c.Member)
            .HasForeignKey<MemberContact>(c => c.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(m => m.Identities)
            .WithOne(i => i.Member)
            .HasForeignKey(i => i.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(m => m.OverPremiums)
            .WithOne(op => op.Member)
            .HasForeignKey(op => op.MemberId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
