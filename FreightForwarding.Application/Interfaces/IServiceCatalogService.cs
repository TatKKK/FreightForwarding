using FreightForwarding.Application.DTOs;

namespace FreightForwarding.Application.Interfaces;

public interface IServiceCatalogService
{
    Task<IReadOnlyList<ServiceListItemResponseDto>> GetServicesAsync(CancellationToken cancellationToken = default);
    Task<ServiceDetailResponseDto?> GetServiceBySlugAsync(string slug, CancellationToken cancellationToken = default);
}
