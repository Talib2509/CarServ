using App.CORE.DataAccess.EntityFramework;
using App.CORE.Entities.Concrete;
using App.DAL.Abstract;
using App.DAL.Concrete.Context;
using App.ENTITIES.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.DAL.Concrete.EntityFramework
{
    public class EfServicesDal : EfEntityRepositoryBase<Services, CarServContext>, IServicesDal
    {
     
    }
}
