using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InsurancePlatform.Domain.Entities.Contract;

namespace InsurancePlatform.Persistence.Configurations.Contract;

public class ContractCategoryConfiguration : IEntityTypeConfiguration<ContractCategory>
{
    public void Configure(EntityTypeBuilder<ContractCategory> builder)
    {
        builder.ToTable("CONTRACT_CATEGORIES");

        builder.HasKey(cc => cc.Id);

        builder.Property(cc => cc.CategoryCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(cc => cc.CategoryName)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(cc => cc.MasterContractId);
        builder.HasIndex(cc => cc.ProductId);
        builder.HasIndex(cc => new { cc.MasterContractId, cc.CategoryCode })
            .IsUnique();

        // Relationships
        builder.HasMany(cc => cc.Enrollments)
            .WithOne(e => e.Category)
            .HasForeignKey(e => e.ContractCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
