using App.BUSINES.Abstract;
using App.BUSINES.Constants;
using App.CORE.Aspects.Autofac.Logging;
using App.CORE.CrossCuttingconcerns.Logging.Log4Net.Loggers;
using App.CORE.Utilities.Business;
using App.CORE.Utilities.Result.Abstract;
using App.CORE.Utilities.Result.Concrete;
using App.DAL.Abstract;
using App.ENTITIES.Concrete;
using App.ENTITIES.DTOs;
using App.ENTITIES.Models;

using MimeKit;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace App.BUSINES.Concrete
{
    public class VerificationCodeManager : IVerificationCodeService
    {
        private readonly IVerificationCodeDal _verificationCodeDal;
        private readonly IUserDal _userDal;
        private readonly TimeSpan _expirationTime = TimeSpan.FromMinutes(3);
        public VerificationCodeManager(IVerificationCodeDal verificationCodeDal, IUserDal userDal)
        {
            _verificationCodeDal = verificationCodeDal;
            _userDal = userDal;
        }

        [LogAspect(typeof(FileLogger))]
        public IResult SendCodeForgotPassword(ResetPassword resetPassword)
        {
            string randomCode = GenerateRandomCode(6);

            var rulesResult = BusinessRules.Run(CheckIfUserExist(resetPassword.Email),
                CheckIfEmailAvailable(resetPassword.Email), SendMail(resetPassword.Email, randomCode));
            if (rulesResult != null)
            {
                return rulesResult;
            }
            var user = _userDal.Get(x => x.Email == resetPassword.Email);
            var verifyCode = new VerificationCode
            {
                UserId = user.Id,
                Code = randomCode,
                CreationTime = DateTime.Now
            };

            _verificationCodeDal.Add(verifyCode);
            Task.Run(() => DeleteExpiredCodes());
            return new SuccessResult(Messages.SendVerifyCode);
        }

        [LogAspect(typeof(FileLogger))]
        public IResult CheckCodeForgotPassword(ResetPassword resetPassword)
        {
            var rulesResult = BusinessRules.Run(CheckIfUserExist(resetPassword.Email), CheckIfEmailAvailable(resetPassword.Email));
            if (rulesResult != null)
            {
                return rulesResult;
            }
            var user = _userDal.Get(x => x.Email == resetPassword.Email);

            var checkCode = _verificationCodeDal.Get(x => x.UserId == user.Id && x.Code == resetPassword.Code);
            if (checkCode == null)
            {
                return new ErrorResult(Messages.CodeNotFound);
            }
            return new SuccessResult(Messages.VerificationSuccessfull);
        }

        [LogAspect(typeof(FileLogger))]
        public IResult CheckVerifyCode(VerificationCodeDto verificationCode)
        {
            var checkCode = _verificationCodeDal.Get(x => x.UserId == verificationCode.UserId && x.Code == verificationCode.Code);
            if (checkCode == null)
            {
                return new ErrorResult(Messages.CodeNotFound);
            }
            return new SuccessResult(Messages.VerificationSuccessfull);
        }

        public IResult DeleteVerifyCode(int userId)
        {
            var deletedCodes = _verificationCodeDal.GetAll(x => x.UserId == userId);
            if (deletedCodes != null)
            {
                foreach (var item in deletedCodes)
                {
                    _verificationCodeDal.Delete(item);
                }
            }
            return new SuccessResult(Messages.VerifyCodesDeleted);
        }

        [LogAspect(typeof(FileLogger))]
        public IResult SendVerifyCode(VerificationCodeDto verificationCode)
        {
            string randomCode = GenerateRandomCode(6);

            var rulesResult = BusinessRules.Run(CheckIfUserIdExist(verificationCode.UserId),
                CheckIfEmailAvailable(verificationCode.Email), SendMail(verificationCode.Email, randomCode));
            if (rulesResult != null)
            {
                return rulesResult;
            }

            var verifyCode = new VerificationCode
            {
                UserId = verificationCode.UserId,
                Code = randomCode,
                CreationTime = DateTime.Now
            };

            _verificationCodeDal.Add(verifyCode);
            Task.Run(() => DeleteExpiredCodes());
            return new SuccessResult(Messages.SendVerifyCode);
        }

        private void DeleteExpiredCodes()
        {
            while (true)
            {
                var allCodes = _verificationCodeDal.GetAll();
                var expiredCodes = allCodes.Where(code => (DateTime.Now - code.CreationTime) > _expirationTime).ToList();

                foreach (var item in expiredCodes)
                {
                    _verificationCodeDal.Delete(item);
                }

                Thread.Sleep(TimeSpan.FromMinutes(1));
            }
        }

        //Business Rules

        private IResult CheckIfUserExist(string email)
        {
            var result = _userDal.GetAll(x => x.Email == email).Any();
            if (!result)
            {
                return new ErrorResult(Messages.UserNotExist);
            }
            return new SuccessResult();
        }

        private IResult CheckIfUserIdExist(int userId)
        {
            var result = _userDal.GetAll(x => x.Id == userId).Any();
            if (!result)
            {
                return new ErrorResult(Messages.UserNotExist);
            }
            return new SuccessResult();
        }

        private IResult CheckIfEmailAvailable(string userEmail)
        {
            var result = BaseCheckIfEmailExist(userEmail);
            if (!result)
            {
                return new ErrorResult(Messages.userEmailNotAvailable);
            }
            return new SuccessResult();
        }

        private bool BaseCheckIfEmailExist(string userEmail)
        {
            return _userDal.GetAll(x => x.Email == userEmail).Any();
        }

        private IResult SendMail(string Email, string randomCode)
        {
            MimeMessage mimeMessage = new();
            MailboxAddress mailboxAddressFrom = new("CarServ", "huseynovmirtalib28@gmail.com");
            mimeMessage.From.Add(mailboxAddressFrom);
            MailboxAddress mailboxAddressTo = new("User", Email);
            mimeMessage.To.Add(mailboxAddressTo);

            BodyBuilder bodyBuilder = new();
            bodyBuilder.HtmlBody = $"<div><h3>Doğrulama Kodu : </h3> <div style='background-color:lightgray;" +
                                                $"width:100%;" +
                                                $"border:1px solid gray;" +
                                                $"border-radius:7px;" +
                                                $"text-align:center;" +
                                                $"font-size:1.5rem;" +
                                                $"font-weight:bolder;" +
                                                $"padding:15px;'>{randomCode}</div></div>";

            mimeMessage.Subject = "Doğrulama Kodu";
            mimeMessage.Body = bodyBuilder.ToMessageBody();



            using (var client = new SmtpClient())
            {
                client.Connect("smtp.gmail.com", 587, false);
                client.Authenticate("huseynovmirtalib28@gmail.com", "syzlffdfsbegofai");
                client.Send(mimeMessage);
                client.Disconnect(true);
            }


            return new SuccessResult(Messages.SendVerifyCode);
        }

        public static string GenerateRandomCode(int length)
        {
            const string validChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*()_+{}|[]:;,.?/";
            var chars = new char[length];
            var rand = new Random();

            for (int i = 0; i < length; i++)
            {
                chars[i] = validChars[rand.Next(validChars.Length)];
            }

            return new string(chars);
        }


    }
}
