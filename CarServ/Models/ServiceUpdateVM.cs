namespace CarServ.Models
{
    public class ServiceUpdateVM
    {
        public int Id { get; set; }
        public string ServicesName { get; set; }
        public string ServiceType { get; set; }
        public int Price { get; set; }
        public int DurationInMinutes { get; set; }
        public string Description { get; set; }

        public IFormFile? ImageFile { get; set; }

        // Yeni əlavə et!
       
    }
}