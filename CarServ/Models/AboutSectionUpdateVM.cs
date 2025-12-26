namespace CarServ.Models
{
    public class AboutSectionUpdateVM
    {
        public int Id { get; set; }
        public string MainTitle { get; set; }
        public int ExperienceYears { get; set; }
        public string Description { get; set; }
        public IFormFile? ImageFile { get; set; }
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
