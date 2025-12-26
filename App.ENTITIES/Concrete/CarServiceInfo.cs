using App.CORE.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.ENTITIES.Concrete
{
    public class CarServiceInfo:IEntity
    {
        public int Id { get; set; }

        public int ExperienceYears { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

      
        public string ImagePath { get; set; }
    }
}
