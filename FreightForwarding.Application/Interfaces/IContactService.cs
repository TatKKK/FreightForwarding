using FreightForwarding.Application.DTOs;

namespace FreightForwarding.Application.Interfaces;

public interface IContactService
{
    Task<ContactMessageCreateResponseDto> CreateMessageAsync(
        ContactMessageCreateRequestDto request,
        CancellationToken cancellationToken = default);
}
