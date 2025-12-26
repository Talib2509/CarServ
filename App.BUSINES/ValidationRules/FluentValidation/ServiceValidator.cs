using App.ENTITIES.Concrete;
using FluentValidation;

namespace App.BUSINES.ValidationRules.FluentValidation
{
    public class ServiceValidator : AbstractValidator<Services>
    {
        public ServiceValidator()
        {
            RuleFor(x => x.ServicesName)
                .NotEmpty().WithMessage("Service name cannot be empty!")
                .MinimumLength(3).WithMessage("Service name must be at least 3 characters!");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description cannot be empty!")
                .MinimumLength(10).WithMessage("Description must be at least 10 characters!");



            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than 0!");

            RuleFor(x => x.DurationInMinutes)
                .GreaterThan(0).WithMessage("Duration must be greater than 0 minutes!");


        }
    }
}
