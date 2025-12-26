using App.ENTITIES.Concrete;
using FluentValidation;

namespace App.BUSINES.ValidationRules.FluentValidation
{
    public class TechnicianValidator : AbstractValidator<Technicians>
    {
        public TechnicianValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("İşçinin adı boş ola bilməz.")
                .MinimumLength(2).WithMessage("İşçinin adı minimum 2 simvoldan ibarət olmalıdır.")
                .MaximumLength(50).WithMessage("İşçinin adı maksimum 50 simvol ola bilər.");

            RuleFor(x => x.Profesion)
                .NotEmpty().WithMessage("İşçinin sahəsi boş ola bilməz.")
                .MinimumLength(2).WithMessage("Sahə minimum 2 simvol olmalıdır.")
                .MaximumLength(50).WithMessage("Sahə maksimum 50 simvol ola bilər.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Haqqında bölməsi boş ola bilməz.")
                .MinimumLength(10).WithMessage("Haqqında bölməsi minimum 10 simvol olmalıdır.")
                .MaximumLength(500).WithMessage("Haqqında bölməsi maksimum 500 simvol ola bilər.");
        }
    }
}
