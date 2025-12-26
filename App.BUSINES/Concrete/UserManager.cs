using App.BUSINES.Abstract;
using App.BUSINES.Constants;
using App.BUSINES.ValidationRules.FluentValidation;
using App.CORE.Aspects.Autofac.Caching;
using App.CORE.Aspects.Autofac.Logging;
using App.CORE.Aspects.Autofac.Validation;
using App.CORE.CrossCuttingconcerns.Logging.Log4Net.Loggers;
using App.CORE.Entities.Concrete;
using App.CORE.Utilities.Business;
using App.CORE.Utilities.Result.Abstract;
using App.CORE.Utilities.Result.Concrete;
using App.DAL.Abstract;
using App.ENTITIES.DTOs;

namespace App.BUSINES.Concrete
{
    public class UserManager : IUserService
    {
        private readonly IUserDal _userDal;
        private readonly IUserImageService _userImageService;

        private readonly IUserOperationClaimService _userOperationClaimService;


        public UserManager(IUserDal userDal, IUserImageService userImageService, IUserOperationClaimService userOperationClaimService)
        {
            _userDal = userDal;
            _userImageService = userImageService;
            ;
            _userOperationClaimService = userOperationClaimService;

        }

        [LogAspect(typeof(FileLogger))]
        //[SecuredOperation("admin,user")]
        [CacheRemoveAspect("IUserService.Get")]
        public IResult Add(User entity)
        {
            var rulesResult = BusinessRules.Run(CheckIfEmailExist(entity.Email));
            if (rulesResult != null)
            {
                return rulesResult;
            }
            _userDal.Add(entity);
            return new SuccessResult(Messages.UserAdded);
        }


        [LogAspect(typeof(FileLogger))]
        //[SecuredOperation("admin,user")]
        [CacheRemoveAspect("IUserService.Get")]
        public IResult Delete(int id)
        {
            var rulesResult = BusinessRules.Run(CheckIfUserIdExist(id));
            if (rulesResult != null)
            {
                return rulesResult;
            }
            var deletedUser = _userDal.Get(x => x.Id == id);
            _userDal.Delete(deletedUser);
            return new SuccessResult(Messages.userDeleted);

        }

        [LogAspect(typeof(FileLogger))]
        //[SecuredOperation("admin,user")]
        [CacheRemoveAspect("IUserService.Get")]
        public IResult DeleteById(int userId)
        {
            var rulesResult = BusinessRules.Run(CheckIfUserIdExist(userId));
            if (rulesResult != null)
            {
                return rulesResult;
            }
            var deletedUser = _userDal.Get(x => x.Id == userId);
            _userImageService.DeleteAllImagesOfUserByUserId(userId);



            var userClaims = _userOperationClaimService.GetAllByUserId(userId);
            foreach (var item in userClaims.Data)
            {
                _userOperationClaimService.Delete(item.UserId, item.OperationClaimId);
            }

            _userDal.Delete(deletedUser);
            return new SuccessResult(Messages.userDeleted);
        }

        [CacheAspect(2)]
        public IDataResult<List<User>> GetAll()
        {
            return new SuccessDataResult<List<User>>(_userDal.GetAll(), Messages.UsersListed);
        }
        [CacheAspect(2)]
        public IDataResult<List<UserDto>> GetAllDto()
        {
            return new SuccessDataResult<List<UserDto>>(_userDal.GetUsersDtos(), Messages.UsersListed);
        }

        public IDataResult<User> GetUserById(int id)
        {
            var user = _userDal.Get(x => x.Id == id);
            if (user != null)
            {
                return new SuccessDataResult<User>(user, Messages.UserListed);
            }
            return new ErrorDataResult<User>(Messages.UserNotExist);
        }

        public IDataResult<List<OperationClaim>> GetClaims(User user)
        {
            var rulesResult = BusinessRules.Run(CheckIfUserIdExist(user.Id));
            if (rulesResult != null)
            {
                return new ErrorDataResult<List<OperationClaim>>(rulesResult.Message);
            }
            return new SuccessDataResult<List<OperationClaim>>(_userDal.GetClaims(user));
        }

        public IDataResult<User> GetUserByMail(string email)
        {
            return new SuccessDataResult<User>(_userDal.Get(x => x.Email == email));
        }


        public IDataResult<UserDto> GetUserDtoById(int userId)
        {
            return new SuccessDataResult<UserDto>(_userDal.GetUsersDtos(x => x.Id == userId).SingleOrDefault(), Messages.UserListed);
        }

        [LogAspect(typeof(FileLogger))]
        //[SecuredOperation("admin,user")]
        [CacheRemoveAspect("IUserService.Get")]
        public IResult Update(User entity)
        {
            var result = BusinessRules.Run(CheckIfUserIdExist(entity.Id), CheckIfEmailAvailable(entity.Email));
            if (result != null)
            {
                return result;
            }

            _userDal.Update(entity);
            return new SuccessResult(Messages.UserUpdated);
        }

        [LogAspect(typeof(FileLogger))]
        //[SecuredOperation("admin,user")]
        [ValidationAspect(typeof(UserValidator))]
        [CacheRemoveAspect("IUserService.Get")]
        public IResult UpdateByDto(UserDto userDto)
        {
            var rulesResult = BusinessRules.Run(CheckIfUserIdExist(userDto.Id), CheckIfEmailAvailable(userDto.Email));
            if (rulesResult != null)
            {
                return rulesResult;
            }

            var updatedUser = _userDal.Get(x => x.Id == userDto.Id && x.Email == userDto.Email);
            if (updatedUser == null)
            {
                return new ErrorResult(Messages.UserNotFound);
            }

            updatedUser.FirstName = userDto.FirstName;
            updatedUser.LastName = userDto.LastName;
            updatedUser.Email = userDto.Email;

            updatedUser.PhoneNumber = userDto.PhoneNumber;


            _userDal.Update(updatedUser);
            return new SuccessResult(Messages.UserUpdated);
        }

        //Business Rules

        private IResult CheckIfUserIdExist(int userId)
        {
            var result = _userDal.GetAll(x => x.Id == userId).Any();
            if (!result)
            {
                return new ErrorResult(Messages.UserNotExist);
            }
            return new SuccessResult();
        }

        private IResult CheckIfEmailExist(string userEmail)
        {
            var result = BaseCheckIfEmailExist(userEmail);
            if (result)
            {
                return new ErrorResult(Messages.UserEmailExist);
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


    }
}
