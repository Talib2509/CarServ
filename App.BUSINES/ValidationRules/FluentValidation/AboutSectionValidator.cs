using App.ENTITIES.Concrete;
using FluentValidation;

namespace App.BUSINES.ValidationRules.FluentValidation
{
    public class AboutSectionValidator : AbstractValidator<AboutSection>
    {
        public AboutSectionValidator()
        {
            RuleFor(x => x.MainTitle)
                .NotEmpty().WithMessage("Main Title cannot be empty")
                .MaximumLength(100).WithMessage("Main Title cannot exceed 100 characters");

            RuleFor(x => x.ExperienceYears)
                .GreaterThan(0).WithMessage("Experience Years must be greater than 0");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description cannot be empty")
                .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters");

            // ImgPath is optional, so no rules needed unless specified
        }
    }
}