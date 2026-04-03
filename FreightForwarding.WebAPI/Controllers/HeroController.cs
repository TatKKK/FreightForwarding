using FreightForwarding.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FreightForwarding.WebAPI.Controllers;

[ApiController]
[Route("api/hero")]
public class HeroController(ICompanyContentService companyContentService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetHero(CancellationToken cancellationToken)
    {
        var hero = await companyContentService.GetHeroSectionAsync(cancellationToken);
        if (hero is null)
        {
            return NotFound(new { message = "Hero section not found." });
        }

        return Ok(hero);
    }
}
