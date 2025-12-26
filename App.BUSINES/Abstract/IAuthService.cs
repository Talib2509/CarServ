
using App.CORE.Entities.Concrete;
using App.CORE.Utilities.Result.Abstract;
using App.CORE.Utilities.Security.JWT;

using App.ENTITIES.DTOs;
using App.ENTITIES.Models;

namespace App.BUSINES.Abstract
{
    public interface IAuthService
    {
        IDataResult<User> Registr(UserForRegisterDto userForRegistrDTo, string password);
        IDataResult<User> Login(UserForLoginDto userForLoginDTo);
        IResult UserExist(string email);
        IDataResult<AccessToken> CreateAccessToken(User user);


        IResult ChangePassword(ChangePasswordModel changePassword);
        IResult AdminChangePassword(ChangePasswordModel changePassword);






    }
}
