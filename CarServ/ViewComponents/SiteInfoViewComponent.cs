using App.BUSINES.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CarServ.ViewComponents
{
    public class SiteInfoViewComponent : ViewComponent
    {
        private readonly IAboutSectionService _aboutSectionService;

        public SiteInfoViewComponent(IAboutSectionService aboutSectionService)
        {
            _aboutSectionService = aboutSectionService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var result = _aboutSectionService.GetAll();
            var aboutSection = result.Success && result.Data != null && result.Data.Any()
                ? result.Data.First() // Yalnız 1 bölmə olduğu üçün
                : null;

            return View(aboutSection); // Default.cshtml-ə model göndərir
        }
    }
}