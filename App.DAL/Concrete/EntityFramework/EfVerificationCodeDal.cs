
using App.CORE.DataAccess.EntityFramework;
using App.DAL.Concrete.Context;
using App.DAL.Abstract;
using App.ENTITIES.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.DAL.Concrete.EntityFramework
{
    public class EfVerificationCodeDal : EfEntityRepositoryBase<VerificationCode, CarServContext>, IVerificationCodeDal
    {
    }
}
