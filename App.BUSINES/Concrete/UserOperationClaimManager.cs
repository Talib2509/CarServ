using App.BUSINES.Abstract;
using App.BUSINES.BusinessAspects.Autofac;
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

namespace App.BUSINES.Concrete
{
    public class UserOperationClaimManager : IUserOperationClaimService
    {
        private readonly IUserOperationClaimDal _userOperationClaimDal;

        public UserOperationClaimManager(IUserOperationClaimDal userOperationClaimDal)
        {
            _userOperationClaimDal = userOperationClaimDal;
        }



        [LogAspect(typeof(FileLogger))]
        [ValidationAspect(typeof(UserOperationValidator))]
        [SecuredOperation("admin")]
        [CacheRemoveAspect("IUserOperationClaimService.Get")]
        public IResult Add(UserOperationClaim userOperationClaim)
        {

            var rulesResult = BusinessRules.Run(CheckIfUserOperationClaimIdExist(userOperationClaim.UserId, userOperationClaim.OperationClaimId));
            if (rulesResult != null)
            {
                return rulesResult;
            }

            _userOperationClaimDal.Add(userOperationClaim);
            return new SuccessResult(Messages.UserClaimAdd);
        }

        [LogAspect(typeof(FileLogger))]
        //[SecuredOperation("admin,user")]
        [CacheRemoveAspect("IUserOperationClaimService.Get")]
        public IResult Delete(int userId, int claimId)
        {
            var deletedClaim = _userOperationClaimDal.Get(x => x.UserId == userId && x.OperationClaimId == claimId);
            if (deletedClaim != null)
            {
                _userOperationClaimDal.Delete(deletedClaim);
                return new SuccessResult(Messages.UserClaimDeleted);
            }
            return new ErrorResult(Messages.UserClaimNotFound);
        }

        [CacheAspect(2)]
        public IDataResult<List<UserOperationClaim>> GetAll()
        {
            return new SuccessDataResult<List<UserOperationClaim>>(_userOperationClaimDal.GetAll(), Messages.UserClaimslisted);
        }

        public IDataResult<List<UserOperationClaim>> GetAllByUserId(int id)
        {
            return new SuccessDataResult<List<UserOperationClaim>>(_userOperationClaimDal.GetAll(x => x.UserId == id), Messages.UserClaimslisted);
        }

        [LogAspect(typeof(FileLogger))]
        [ValidationAspect(typeof(UserOperationValidator))]
        [SecuredOperation("admin")]
        [CacheRemoveAspect("IUserOperationClaimService.Get")]
        public IResult Update(UserOperationClaim userOperationClaim)
        {
            var rulesResult = BusinessRules.Run(CheckIfUserOperationClaimIdExist(userOperationClaim.UserId, userOperationClaim.OperationClaimId));
            if (rulesResult != null)
            {
                return rulesResult;
            }

            _userOperationClaimDal.Update(userOperationClaim);
            return new SuccessResult(Messages.UserClaimUpdate);
        }

        //Business Rules

        private IResult CheckIfUserOperationClaimIdExist(int userId, int claimId)
        {
            var result = _userOperationClaimDal.GetAll(x => x.UserId == userId && x.OperationClaimId == claimId).Any();
            if (result)
            {
                return new ErrorResult(Messages.UserClaimExist);
            }
            return new SuccessResult();
        }

    }
}
