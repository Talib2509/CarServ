using App.CORE.Entities.Concrete;
using App.CORE.Utilities.Result.Abstract;

namespace App.BUSINES.Abstract
{
    public interface IUserOperationClaimService
    {
        IResult Delete(int id, int claimId);
        IResult Add(UserOperationClaim entity);
        IResult Update(UserOperationClaim entity);
        IDataResult<List<UserOperationClaim>> GetAll();
        IDataResult<List<UserOperationClaim>> GetAllByUserId(int id);
    }
}
