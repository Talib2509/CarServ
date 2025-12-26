using App.CORE.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.ENTITIES.Concrete
{
    public class Service_ServiceType:IEntity
    {
        public int Id { get; set; }
        public int ServiceId { get; set; }
        public int ServiceTypeId { get; set; }
    }
}
