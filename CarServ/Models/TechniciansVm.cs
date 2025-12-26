// Models/TechnicianUpdateVM.cs
namespace CarServ.Models
{
    public class TechnicianUpdateVM
    {
        public int Id { get; set; }


        public string Name { get; set; }

        public string Profesion { get; set; }

        public string? Description { get; set; }

        // Mövcud şəkil yolu (görünüş üçün)
        public string? CurrentImagePath { get; set; }

        // Yeni şəkil (istifadəçi seçərsə)
        public IFormFile? ImageFile { get; set; }
    }
}