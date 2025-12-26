using App.CORE.DataAccess.EntityFramework;
using App.CORE.Entities.Concrete;
using App.DAL.Concrete.Context;

using App.DAL.Abstract;
using App.ENTITIES.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace App.DAL.Concrete.EntityFramework
{
    public class EfOperationClaimDal : EfEntityRepositoryBase<OperationClaim,CarServContext >, IOperationClaimDal
    {
        public List<ClaimDto> GetClaims(Expression<Func<ClaimDto, bool>> filter = null)
        {
            using (var context = new CarServContext())
            {
                var result = from operationClaim in context.OperationClaims
                             join userOperationClaim in context.UserOperationClaims on operationClaim.Id equals userOperationClaim.OperationClaimId
                             join user in context.Users on userOperationClaim.UserId equals user.Id
                             select new ClaimDto
                             {
                                 Id = userOperationClaim.Id,
                                 UserId = user.Id,
                                 UserName = user.FirstName + " " + user.LastName,
                                 OperationClaimId = operationClaim.Id,
                                 ClaimName = operationClaim.Name
                             };
                return filter == null
                    ? result.ToList()
                    : result.Where(filter).ToList();
            }
        }
    }
}
