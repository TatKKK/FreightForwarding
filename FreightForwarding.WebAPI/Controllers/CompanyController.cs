using FreightForwarding.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FreightForwarding.WebAPI.Controllers;

[ApiController]
[Route("api/company")]
public class CompanyController(ICompanyContentService companyContentService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetCompany(CancellationToken cancellationToken)
    {
        var company = await companyContentService.GetCompanyProfileAsync(cancellationToken);
        if (company is null)
        {
            return NotFound(new { message = "Company profile not found." });
        }

        return Ok(company);
    }
}
