using App.CORE.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.ENTITIES.DTOs
{
    public class TechniciansDto:IDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Profesion { get; set; }
        public string? ImgPath { get; set; }
    }
}
