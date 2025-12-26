
using App.DAL.Concrete.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.CORE.Entities.Concrete;
using App.DAL.Abstract;
using App.CORE.DataAccess.EntityFramework;

namespace App.DAL.Concrete.EntityFramework
{
    public class EfUserImageDal : EfEntityRepositoryBase<UserImage, CarServContext>, IUserImageDal
    {

    }
}
