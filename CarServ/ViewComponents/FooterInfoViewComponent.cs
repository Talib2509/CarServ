using App.BUSINES.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CarServ.ViewComponents
{
    public class FooterInfoViewComponent : ViewComponent
    {
        private readonly IAboutSectionService _aboutSectionService;

        public FooterInfoViewComponent(IAboutSectionService aboutSectionService)
        {
            _aboutSectionService = aboutSectionService;
        }

        public IViewComponentResult Invoke()
        {
            var result = _aboutSectionService.GetAll();
            var aboutSection = result.Success && result.Data != null && result.Data.Any()
                ? result.Data.First()
                : null;

            return View(aboutSection);
        }
    }
}   