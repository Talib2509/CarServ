using App.CORE.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.ENTITIES.DTOs
{
    public class AboutSectionDto:IDto
    {
        
        public string MainTitle { get; set; } 
        public int ExperienceYears { get; set; } // e.g., 15
        public string Description { get; set; } // Main paragraph text
        public string ImageUrl { get; set; } // Path to the background or featured image
        public string Address { get; set; }
        public string WeekdaysHours { get; set; }
        public string WeekendHours { get; set; }
        public string Phone { get; set; }
        public string? FacebookUrl { get; set; }
        public string? TwitterUrl { get; set; }
        public string? LinkedInUrl { get; set; }
        public string? InstagramUrl { get; set; }
        public string? EmailUrl { get; set; }

    }
}
