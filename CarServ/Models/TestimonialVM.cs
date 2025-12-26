
// Models/TestimonialUpdateVM.cs
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace CarServ.Models
{
    public class TestimonialUpdateVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad və soyad daxil edin")]
        [Display(Name = "Ad Soyad")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Peşə/vəzifə daxil edin")]
        [Display(Name = "Peşə / Vəzifə")]
        public string Profesion { get; set; }

        [Required(ErrorMessage = "Rəy yazısı daxil edin")]
        [Display(Name = "Rəy")]
        public string Comment { get; set; }

        [Range(1, 5, ErrorMessage = "Reytinq 1-5 arası olmalıdır")]
        public int Rating { get; set; } = 5;

        public string? CurrentImagePath { get; set; }

        public IFormFile? ImageFile { get; set; }
    }
}
