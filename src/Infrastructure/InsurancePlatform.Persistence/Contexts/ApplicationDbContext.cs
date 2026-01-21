using Microsoft.EntityFrameworkCore;
using InsurancePlatform.Domain.Entities.Configuration;
using InsurancePlatform.Domain.Entities.Product;
using InsurancePlatform.Domain.Entities.Member;
using InsurancePlatform.Domain.Entities.Contract;
using InsurancePlatform.Domain.Entities.Billing;

namespace InsurancePlatform.Persistence.Contexts;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Configuration Module
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Currency> Currencies => Set<Currency>();
    public DbSet<Tax> Taxes => Set<Tax>();
    public DbSet<BillingFee> BillingFees => Set<BillingFee>();
    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<FOB> FOBs => Set<FOB>();

    // Product Module
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductLimit> ProductLimits => Set<ProductLimit>();
    public DbSet<ProductFOB> ProductFOBs => Set<ProductFOB>();
    public DbSet<BenefitOption> BenefitOptions => Set<BenefitOption>();
    public DbSet<ProductFOBEligibility> ProductFOBEligibilities => Set<ProductFOBEligibility>();
    public DbSet<ProductFOBRate> ProductFOBRates => Set<ProductFOBRate>();
    public DbSet<ProductBrokerCommission> ProductBrokerCommissions => Set<ProductBrokerCommission>();
    
    // Member Module
    public DbSet<Domain.Entities.Member.Member> Members => Set<Domain.Entities.Member.Member>();
    public DbSet<MemberAddress> MemberAddresses => Set<MemberAddress>();
    public DbSet<MemberContact> MemberContacts => Set<MemberContact>();
    public DbSet<MemberIdentity> MemberIdentities => Set<MemberIdentity>();
    public DbSet<MemberOverPremium> MemberOverPremiums => Set<MemberOverPremium>();
    public DbSet<BrokerInfo> BrokerInfos => Set<BrokerInfo>();
    
    // Contract Module
    public DbSet<Domain.Entities.Contract.Contract> Contracts => Set<Domain.Entities.Contract.Contract>();
    public DbSet<ContractCategory> ContractCategories => Set<ContractCategory>();
    public DbSet<ContractBroker> ContractBrokers => Set<ContractBroker>();
    public DbSet<ContractMemberEnrollment> ContractMemberEnrollments => Set<ContractMemberEnrollment>();
    public DbSet<Endorsement> Endorsements => Set<Endorsement>();
    public DbSet<MembersEndorsement> MembersEndorsements => Set<MembersEndorsement>();
    public DbSet<MemberPremiumEndorsement> MemberPremiumEndorsements => Set<MemberPremiumEndorsement>();
    
    // Billing Module
    public DbSet<BillingAccount> BillingAccounts => Set<BillingAccount>();
    public DbSet<BillingInstallment> BillingInstallments => Set<BillingInstallment>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceInstallment> InvoiceInstallments => Set<InvoiceInstallment>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all configurations from assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Global query filter for soft delete
        modelBuilder.Entity<Product>().HasQueryFilter(p => !p.IsDeleted);
    }
}
