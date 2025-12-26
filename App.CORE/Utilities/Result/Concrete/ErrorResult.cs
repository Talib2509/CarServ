using App.CORE.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.CORE.Utilities.Result.Concrete
{
    public class ErrorResult : Result
    {
        public ErrorResult() : base(false)
        {

        }

        public ErrorResult(string message) : base(false, message)
        {

        }
        public ErrorResult(User codeNotFound) : base(false, "İstifadəçi tapılmadı.")
        {
        }



    }
}
