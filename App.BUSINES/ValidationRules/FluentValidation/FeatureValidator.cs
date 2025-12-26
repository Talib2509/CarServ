using App.ENTITIES.Concrete;
using FluentValidation;

namespace App.BUSINES.ValidationRules.FluentValidation
{
    public class FeatureValidator : AbstractValidator<Feature>
    {
        public FeatureValidator()
        {
            RuleFor(f => f.Title)
                .NotEmpty().WithMessage("Başlıq boş ola bilməz")
                .MinimumLength(3).WithMessage("Başlıq ən az 3 simvol olmalıdır")
                .MaximumLength(100).WithMessage("Başlıq 100 simvoldan çox ola bilməz");

            RuleFor(f => f.Description)
                .NotEmpty().WithMessage("Açıqlama boş ola bilməz")
                .MaximumLength(500).WithMessage("Açıqlama 500 simvoldan çox ola bilməz");

            RuleFor(f => f.Icon)
                .NotEmpty().WithMessage("İkon boş ola bilməz")
                .MaximumLength(50).WithMessage("İkon adı çox uzundur");
        }
    }
}
