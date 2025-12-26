using App.ENTITIES.Concrete;

namespace CarServ.Models
{
    public class HomeModel
    {
        public List<Booking> Booking { get; set; }
        public List<Technicians>Technicians { get; set; }
        public List<Services> Services { get; set; }
        public List<string> ServiceTypes { get; set; } = new();
        public string ActiveType { get; set; } = string.Empty; // Bu çox vacib!

    }
}
