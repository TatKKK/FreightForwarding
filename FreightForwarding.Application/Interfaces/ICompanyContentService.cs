using FreightForwarding.Application.DTOs;

namespace FreightForwarding.Application.Interfaces;

public interface ICompanyContentService
{
    Task<CompanyProfileResponseDto?> GetCompanyProfileAsync(CancellationToken cancellationToken = default);
    Task<HeroSectionResponseDto?> GetHeroSectionAsync(CancellationToken cancellationToken = default);
}
