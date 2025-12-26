// Models/ViewModels/HeaderBackgroundUpdateVM.cs
public class HeaderBackgroundUpdateVM
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    // Mövcud şəkillərin yolu (göstərmək üçün)
    public string? CurrentImgPath { get; set; }
    public string? CurrentBackground { get; set; }

    // Yeni yüklənəcək fayllar
    public IFormFile? MainImage { get; set; }
    public IFormFile? BackgroundImage { get; set; }
}