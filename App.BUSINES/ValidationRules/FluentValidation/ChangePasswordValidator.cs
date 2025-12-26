using App.ENTITIES.Models;
using FluentValidation;

namespace App.BUSINES.ValidationRules.FluentValidation
{
    public class ChangePasswordValidator : AbstractValidator<ChangePasswordModel>
    {
        public ChangePasswordValidator()
        {
            RuleFor(x => x.Email).NotEmpty();

            RuleFor(x => x.NewPassword).NotEmpty();
        }
    }
}
