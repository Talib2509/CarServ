using App.CORE.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.ENTITIES.Concrete
{

    public class Testimonial : IEntity
    {
        public int Id { get; set; }
        public string FullName { get; set; }
      
        public string Profesion { get; set; }
        public string Comment { get; set; }       
        public int Rating { get; set; } = 5;                    
        public string? ImagePath { get; set; }                  
        public DateTime CreatedAt { get; set; } 
                 
    }
}

