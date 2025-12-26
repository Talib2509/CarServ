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
using App.ENTITIES.DTOs;

namespace App.BUSINES.Concrete
{
    public class OperationClaimManager : IOperationClaimService
    {
        private readonly IOperationClaimDal _operationClaimDal;

        public OperationClaimManager(IOperationClaimDal operationClaimDal)
        {
            _operationClaimDal = operationClaimDal;
        }

        [LogAspect(typeof(FileLogger))]
        [ValidationAspect(typeof(OperationCValidator))]
        //[SecuredOperation("admin")]
        [CacheRemoveAspect("IOperationClaimService.Get")]
        public IResult Add(OperationClaim entity)
        {
            var rulesResult = BusinessRules.Run(CheckIfOperationClaimIdExist(entity.Name));
            if (rulesResult != null)
            {
                return rulesResult;
            }

            _operationClaimDal.Add(entity);
            return new SuccessResult(Messages.ClaimAdd);
        }

        [LogAspect(typeof(FileLogger))]
        [ValidationAspect(typeof(OperationCValidator))]
        [SecuredOperation("admin")]
        [CacheRemoveAspect("IOperationClaimService.Get")]
        public IResult Delete(int id)
        {
            var deletedClaim = _operationClaimDal.Get(x => x.Id == id);
            if (deletedClaim != null)
            {
                _operationClaimDal.Delete(deletedClaim);
                return new SuccessResult(Messages.ClaimDeleted);
            }
            return new ErrorResult(Messages.ClaimNotFound);
        }

        [CacheAspect(5)]
        public IDataResult<List<OperationClaim>> GetAll()
        {
            return new SuccessDataResult<List<OperationClaim>>(_operationClaimDal.GetAll(), Messages.ClaimsListed);
        }

        [CacheAspect(5)]
        public IDataResult<List<ClaimDto>> GetClaimByUsers(int claimId)
        {
            return new SuccessDataResult<List<ClaimDto>>(_operationClaimDal.GetClaims(x => x.OperationClaimId == claimId), Messages.ClaimsListed);
        }

        public IDataResult<OperationClaim> GetEntityById(int id)
        {
            return new SuccessDataResult<OperationClaim>(_operationClaimDal.Get(x => x.Id == id), Messages.ClaimListed);
        }

        public IDataResult<List<ClaimDto>> GetClaimsById(int claimId)
        {
            return new SuccessDataResult<List<ClaimDto>>(_operationClaimDal.GetClaims(x => x.OperationClaimId == claimId), Messages.ClaimsListed);
        }

        [LogAspect(typeof(FileLogger))]
        [ValidationAspect(typeof(OperationCValidator))]
        [SecuredOperation("admin")]
        [CacheRemoveAspect("IOperationClaimService.Get")]
        public IResult Update(OperationClaim entity)
        {
            var rulesResult = BusinessRules.Run(CheckIfOperationClaimIdExist(entity.Name));
            if (rulesResult != null)
            {
                return rulesResult;
            }

            _operationClaimDal.Update(entity);
            return new SuccessResult(Messages.ClaimAdd);
        }

        //Business Rules

        private IResult CheckIfOperationClaimIdExist(string claim)
        {
            var result = _operationClaimDal.GetAll(u => u.Name.ToLower() == claim.ToLower()).Any();
            if (result)
            {
                return new ErrorResult(Messages.ClaimExist);
            }
            return new SuccessResult();
        }

        public IDataResult<OperationClaim> GetById(int id)
        {
            throw new NotImplementedException();
        }


    }
}
