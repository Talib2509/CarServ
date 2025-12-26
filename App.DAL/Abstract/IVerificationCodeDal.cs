using App.CORE.DataAccess;
using App.CORE.Entities.Concrete;
using App.ENTITIES.Concrete;
using App.ENTITIES.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.DAL.Abstract
{
    public interface IVerificationCodeDal : IEntityRepository<VerificationCode>
    {

    }
}
