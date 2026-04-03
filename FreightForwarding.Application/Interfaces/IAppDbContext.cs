using FreightForwarding.Domain.Entities;

namespace FreightForwarding.Application.Interfaces;

public interface IAppDbContext
{
    IQueryable<Tenant> Tenants { get; }
    IQueryable<SubscriptionPlan> SubscriptionPlans { get; }
    IQueryable<TenantSubscription> TenantSubscriptions { get; }
    IQueryable<ApiKey> ApiKeys { get; }
    IQueryable<CompanyProfile> CompanyProfiles { get; }
    IQueryable<HeroSection> HeroSections { get; }
    IQueryable<Service> Services { get; }
    IQueryable<TrainingCourse> TrainingCourses { get; }
    IQueryable<ContactMessage> ContactMessages { get; }

    Task AddContactMessageAsync(ContactMessage message, CancellationToken cancellationToken = default);
    Task UpdateApiKeyLastUsedAsync(int apiKeyId, DateTime usedAtUtc, CancellationToken cancellationToken = default);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
