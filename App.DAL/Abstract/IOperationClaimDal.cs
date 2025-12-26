
using App.CORE.DataAccess;
using App.CORE.Entities.Concrete;
using App.ENTITIES.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace App.DAL.Abstract
{
    public interface IOperationClaimDal : IEntityRepository<OperationClaim>
    {
        List<ClaimDto> GetClaims(Expression<Func<ClaimDto, bool>> filter = null);
    }
}
