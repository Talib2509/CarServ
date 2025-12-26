using App.CORE.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.ENTITIES.Concrete
{
    public class ServiceType:IEntity
    {
        public int Id { get; set; }
        public string TypeName { get; set; }
    }
}
