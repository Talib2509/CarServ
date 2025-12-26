using App.CORE.Entities.Concrete;
using App.CORE.Service;
using App.CORE.Utilities.Result.Abstract;
using App.ENTITIES.DTOs;

namespace App.BUSINES.Abstract
{
    public interface IOperationClaimService : IServiceRepository<OperationClaim>
    {
        IDataResult<List<ClaimDto>> GetClaimsById(int claimId);

    }
}
