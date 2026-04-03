using FreightForwarding.Application.DTOs;
using FreightForwarding.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FreightForwarding.WebAPI.Controllers;

[ApiController]
[Route("api/contact")]
public class ContactController(IContactService contactService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateContactMessage(
        [FromBody] ContactMessageCreateRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await contactService.CreateMessageAsync(request, cancellationToken);
        return CreatedAtAction(nameof(CreateContactMessage), new { id = result.Id }, result);
    }
}
