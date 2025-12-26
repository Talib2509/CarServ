using App.CORE.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.ENTITIES.Concrete
{
    public class Booking:IEntity
    {
        public int BookingId { get; set; }
        public int UserId { get; set; }                    // Əlavə edildi
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public DateTime ServiceDate { get; set; }          // ServiceData → ServiceDate (daha düzgün ad)
        public string ServiceName { get; set; }
        public string Description { get; set; }
        public string Status { get; set; } = "Pending";
    }
}
