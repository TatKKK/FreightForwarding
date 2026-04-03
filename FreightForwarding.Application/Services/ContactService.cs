using FluentValidation;
using FreightForwarding.Application.DTOs;
using FreightForwarding.Application.Interfaces;
using FreightForwarding.Domain.Entities;

namespace FreightForwarding.Application.Services;

public class ContactService(
    IAppDbContext dbContext,
    ITenantContext tenantContext,
    IValidator<ContactMessageCreateRequestDto> validator) : IContactService
{
    public async Task<ContactMessageCreateResponseDto> CreateMessageAsync(
        ContactMessageCreateRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var message = new ContactMessage
        {
            TenantId = tenantContext.TenantId,
            FullName = request.FullName.Trim(),
            CompanyName = request.CompanyName?.Trim(),
            Email = request.Email.Trim(),
            Phone = request.Phone?.Trim(),
            Subject = request.Subject?.Trim(),
            Message = request.Message.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            IsProcessed = false
        };

        await dbContext.AddContactMessageAsync(message, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new ContactMessageCreateResponseDto(
            message.Id,
            message.FullName,
            message.Email,
            message.Message,
            message.CreatedAtUtc);
    }
}
