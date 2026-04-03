using FluentValidation;
using FreightForwarding.Application.DTOs;
using FreightForwarding.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FreightForwarding.Application.Validators;

public class ServiceRequestValidator : AbstractValidator<ServiceRequestDto>
{
    public ServiceRequestValidator(IAppDbContext dbContext, ITenantContext tenantContext)
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Slug)
            .NotEmpty()
            .MaximumLength(160)
            .MustAsync(async (slug, cancellationToken) =>
            {
                var normalized = slug.Trim().ToLowerInvariant();
                return !await dbContext.Services.AnyAsync(
                    s => s.TenantId == tenantContext.TenantId && s.Slug == normalized,
                    cancellationToken);
            })
            .WithMessage("Slug must be unique.");
    }
}
