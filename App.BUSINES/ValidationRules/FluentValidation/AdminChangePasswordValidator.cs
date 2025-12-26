using App.ENTITIES.Models;
using FluentValidation;

namespace App.BUSINES.ValidationRules.FluentValidation
{
    public class AdminChangePasswordValidator : AbstractValidator<ChangePasswordModel>
    {
        public AdminChangePasswordValidator()
        {
            RuleFor(x => x.Email).NotEmpty();
            RuleFor(x => x.NewPassword).NotEmpty();
        }
    }
}
