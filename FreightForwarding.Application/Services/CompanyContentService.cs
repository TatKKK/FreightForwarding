using FreightForwarding.Application.DTOs;
using FreightForwarding.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FreightForwarding.Application.Services;

public class CompanyContentService(
    IAppDbContext dbContext,
    ITenantContext tenantContext) : ICompanyContentService
{
    public async Task<CompanyProfileResponseDto?> GetCompanyProfileAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.CompanyProfiles
            .Where(x => x.TenantId == tenantContext.TenantId)
            .Select(x => new CompanyProfileResponseDto(
                x.Id,
                x.CompanyName,
                x.Tagline,
                x.AboutText,
                x.MissionText,
                x.VisionText,
                x.Phone,
                x.Email,
                x.Address,
                x.WorkingHours,
                x.FacebookUrl,
                x.LinkedInUrl,
                x.UpdatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<HeroSectionResponseDto?> GetHeroSectionAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.HeroSections
            .Where(x => x.TenantId == tenantContext.TenantId)
            .Select(x => new HeroSectionResponseDto(
                x.Id,
                x.Title,
                x.Subtitle,
                x.BackgroundImageUrl,
                x.PrimaryButtonText,
                x.PrimaryButtonLink,
                x.SecondaryButtonText,
                x.SecondaryButtonLink,
                x.UpdatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
