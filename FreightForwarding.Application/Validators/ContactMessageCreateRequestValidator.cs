using FluentValidation;
using FreightForwarding.Application.DTOs;

namespace FreightForwarding.Application.Validators;

public class ContactMessageCreateRequestValidator : AbstractValidator<ContactMessageCreateRequestDto>
{
    public ContactMessageCreateRequestValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(200);

        RuleFor(x => x.Message)
            .NotEmpty()
            .MaximumLength(4000);
    }
}
