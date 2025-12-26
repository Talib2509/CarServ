using App.CORE.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.ENTITIES.DTOs
{
    public class FeatureDto:IDto
    {
        public string? Icon { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string? ImgPath { get; set; }
    }
}
