using App.CORE.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.ENTITIES.Concrete
{
    public class Services:IEntity
    {
        public int Id { get; set; }
        public string ServicesName { get; set; }
        public int Price { get; set; }
        public string? ImgPath { get; set; }
        public string ServiceType { get; set; } 
        public int DurationInMinutes { get; set; }
        public string Description { get; set; }
        
     
    }
}
