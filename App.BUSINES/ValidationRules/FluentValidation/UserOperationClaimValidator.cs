using App.CORE.Entities.Concrete;
using FluentValidation;

namespace App.BUSINES.ValidationRules.FluentValidation
{
    public class UserOperationClaimValidator : AbstractValidator<UserOperationClaim>
    {
        public UserOperationClaimValidator()
        {
            RuleFor(x => x.UserId).NotNull();
            RuleFor(x => x.UserId).NotEmpty();
            RuleFor(x => x.OperationClaimId).NotNull();
            RuleFor(x => x.OperationClaimId).NotEmpty();
        }
    }
}
