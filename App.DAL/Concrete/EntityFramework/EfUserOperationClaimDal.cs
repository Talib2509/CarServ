
using App.DAL.Concrete.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.CORE.DataAccess.EntityFramework;
using App.CORE.Entities.Concrete;
using App.DAL.Abstract;

namespace App.DAL.Concrete.EntityFramework
{
    public class EfUserOperationClaimDal : EfEntityRepositoryBase<UserOperationClaim, CarServContext>, IUserOperationClaimDal
    {
    }
}
