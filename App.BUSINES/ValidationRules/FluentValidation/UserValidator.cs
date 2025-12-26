using App.ENTITIES.DTOs;
using FluentValidation;

namespace App.BUSINES.ValidationRules.FluentValidation
{
    public class UserValidator : AbstractValidator<UserDto>
    {
        public UserValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().WithMessage("Lütfen adınızı yazın");
            RuleFor(x => x.LastName).NotEmpty().WithMessage("Lütfen soyadınızı yazın");
            RuleFor(x => x.Email).NotEmpty().WithMessage("Lütfen e-posta adresinizi yazın");
            RuleFor(x => x.Email).EmailAddress().WithMessage("Lütfen geçerli bir e-posta adresi yazın");

            RuleFor(x => x.PhoneNumber).NotEmpty().WithMessage("Lütfen telefon numaranızı yazın");

        }
    }
}
