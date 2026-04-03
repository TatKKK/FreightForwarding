using FreightForwarding.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FreightForwarding.WebAPI.Controllers;

[ApiController]
[Route("api/services")]
public class ServicesController(IServiceCatalogService serviceCatalogService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetServices(CancellationToken cancellationToken)
    {
        var services = await serviceCatalogService.GetServicesAsync(cancellationToken);
        return Ok(services);
    }

    [HttpGet("{slug}")]
    public async Task<IActionResult> GetBySlug(string slug, CancellationToken cancellationToken)
    {
        var service = await serviceCatalogService.GetServiceBySlugAsync(slug, cancellationToken);
        if (service is null)
        {
            return NotFound(new { message = $"Service '{slug}' was not found." });
        }

        return Ok(service);
    }
}
