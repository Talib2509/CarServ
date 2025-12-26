using App.ENTITIES.Concrete;
using FluentValidation;

namespace App.BUSINES.ValidationRules.FluentValidation
{

    public class InboxValidator : AbstractValidator<Inbox>
    {
        public InboxValidator()
        {
            RuleFor(x => x.UserName).NotEmpty().WithMessage("Ad boş ola bilməz.");
            RuleFor(x => x.UserEmail).NotEmpty().EmailAddress().WithMessage("Email düzgün deyil.");
            RuleFor(x => x.Subject).NotEmpty().WithMessage("Mövzu boş ola bilməz.");
            RuleFor(x => x.Body).NotEmpty().WithMessage("Mesaj boş ola bilməz.");
        }
    }
}
