using FreightForwarding.Application.DTOs;
using FreightForwarding.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FreightForwarding.Application.Services;

public class ServiceCatalogService(
    IAppDbContext dbContext,
    ITenantContext tenantContext) : IServiceCatalogService
{
    public async Task<IReadOnlyList<ServiceListItemResponseDto>> GetServicesAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Services
            .Where(x => x.TenantId == tenantContext.TenantId && x.IsActive)
            .OrderBy(x => x.SortOrder)
            .Select(x => new ServiceListItemResponseDto(
                x.Id,
                x.Title,
                x.Slug,
                x.ShortDescription,
                x.IconName,
                x.SortOrder))
            .ToListAsync(cancellationToken);
    }

    public async Task<ServiceDetailResponseDto?> GetServiceBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var normalizedSlug = slug.Trim().ToLowerInvariant();

        return await dbContext.Services
            .Where(x => x.TenantId == tenantContext.TenantId && x.IsActive && x.Slug == normalizedSlug)
            .Select(x => new ServiceDetailResponseDto(
                x.Id,
                x.Title,
                x.Slug,
                x.ShortDescription,
                x.FullDescription,
                x.IconName,
                x.SortOrder,
                x.UpdatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
