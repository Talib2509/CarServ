using App.CORE.Entities.Concrete;
using FluentValidation;

namespace App.BUSINES.ValidationRules.FluentValidation
{
    public class UserOperationValidator : AbstractValidator<UserOperationClaim>
    {
        public UserOperationValidator()
        {
            RuleFor(x => x.UserId).NotEmpty().NotNull();
            RuleFor(x => x.OperationClaimId).NotEmpty().NotNull();
        }
    }
}
