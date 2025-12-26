using App.ENTITIES.Concrete;
using FluentValidation;

namespace App.BUSINES.ValidationRules.FluentValidation
{
    public class BookingValidator : AbstractValidator<Booking>
    {
        public BookingValidator()
        {
            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("Ad boş ola bilməz!");

            RuleFor(x => x.UserEmail)
                .NotEmpty().EmailAddress().WithMessage("Düzgün email daxil edin!");

            RuleFor(x => x.ServiceName)
                .NotEmpty().WithMessage("Service seçilməlidir!");

            RuleFor(x => x.ServiceDate)
                .NotEmpty().WithMessage("Service tarixi boş ola bilməz!");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Təsvir boş ola bilməz!");
        }
    }
}
