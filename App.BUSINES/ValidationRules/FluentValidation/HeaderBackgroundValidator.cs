using App.ENTITIES.Concrete;
using FluentValidation;

namespace App.BUSINES.ValidationRules.FluentValidation
{
    public class HeaderBackgroundValidator : AbstractValidator<HeaderBackground>
    {
        public HeaderBackgroundValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Ad boş ola bilməz.")
                .MaximumLength(100).WithMessage("Ad maksimum 100 simvol ola bilər.");

            RuleFor(x => x.ImgPath)
                .MaximumLength(500).WithMessage("Şəkil yolu çox uzundur.");
            RuleFor(x => x.Background)
               .MaximumLength(500).WithMessage("Şəkil yolu çox uzundur.");
            RuleFor(f => f.Description)
           .NotEmpty().WithMessage("Açıqlama boş ola bilməz")
           .MaximumLength(500).WithMessage("Açıqlama 500 simvoldan çox ola bilməz");
        }
    }
}