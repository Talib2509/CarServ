using App.ENTITIES.Concrete;
using FluentValidation;

namespace App.BUSINES.ValidationRules.FluentValidation
{
    public class ServiceTypeValidator : AbstractValidator<ServiceType>
    {
        public ServiceTypeValidator()
        {
            RuleFor(x => x.TypeName)
                .NotEmpty().WithMessage("Ad boş ola bilməz!");
        }
    }
}
