using FluentValidation;
using FreightForwarding.Application.DTOs;

namespace FreightForwarding.Application.Validators;

public class TrainingCourseRequestValidator : AbstractValidator<TrainingCourseRequestDto>
{
    public TrainingCourseRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0);
    }
}
