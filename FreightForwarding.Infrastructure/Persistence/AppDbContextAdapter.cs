using FreightForwarding.Application.Interfaces;
using FreightForwarding.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FreightForwarding.Infrastructure.Persistence;

public class AppDbContextAdapter(FreightForwardingDbContext dbContext) : IAppDbContext
{
    public IQueryable<Tenant> Tenants => dbContext.Tenants.AsNoTracking();
    public IQueryable<SubscriptionPlan> SubscriptionPlans => dbContext.SubscriptionPlans.AsNoTracking();
    public IQueryable<TenantSubscription> TenantSubscriptions => dbContext.TenantSubscriptions.AsNoTracking();
    public IQueryable<ApiKey> ApiKeys => dbContext.ApiKeys.AsNoTracking();
    public IQueryable<CompanyProfile> CompanyProfiles => dbContext.CompanyProfiles.AsNoTracking();
    public IQueryable<HeroSection> HeroSections => dbContext.HeroSections.AsNoTracking();
    public IQueryable<Service> Services => dbContext.Services.AsNoTracking();
    public IQueryable<TrainingCourse> TrainingCourses => dbContext.TrainingCourses.AsNoTracking();
    public IQueryable<ContactMessage> ContactMessages => dbContext.ContactMessages.AsNoTracking();

    public Task AddContactMessageAsync(ContactMessage message, CancellationToken cancellationToken = default)
    {
        return dbContext.ContactMessages.AddAsync(message, cancellationToken).AsTask();
    }

    public async Task UpdateApiKeyLastUsedAsync(int apiKeyId, DateTime usedAtUtc, CancellationToken cancellationToken = default)
    {
        var apiKey = await dbContext.ApiKeys.FirstOrDefaultAsync(x => x.Id == apiKeyId, cancellationToken);
        if (apiKey is not null)
        {
            apiKey.LastUsedAtUtc = usedAtUtc;
        }
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
