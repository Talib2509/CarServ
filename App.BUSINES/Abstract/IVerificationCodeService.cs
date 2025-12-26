using App.CORE.Utilities.Result.Abstract;
using App.ENTITIES.DTOs;
using App.ENTITIES.Models;

namespace App.BUSINES.Abstract
{
    public interface IVerificationCodeService
    {
        IResult SendVerifyCode(VerificationCodeDto verificationCode);
        IResult CheckVerifyCode(VerificationCodeDto verificationCode);
        IResult SendCodeForgotPassword(ResetPassword resetPassword);
        IResult CheckCodeForgotPassword(ResetPassword resetPassword);
        IResult DeleteVerifyCode(int userId);
    }
}
