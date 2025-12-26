using App.BUSINES.Abstract;
using App.ENTITIES.Concrete;
using CarServ.Models;
using log4net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarServ.Controllers
{
    public class HomeController : Controller
    {
        private readonly IInboxService _inboxService;
        private readonly IBookingService _bookingService;
        private readonly ITechniciansService _technicianService;
        private readonly IServicesService _servicesService;
        private readonly IFeatureService _featureService;
        private readonly ITestimonialService _testmonialService;
        private readonly IHeaderBackgroundService _headerBackgroundService;
        private readonly IAboutSectionService _aboutSectionService;
        private readonly IUserService _userService;
        private static readonly ILog log =
       LogManager.GetLogger(typeof(HomeController));


        public HomeController(IInboxService inboxService,
                              IBookingService bookingService,
                              IServicesService servicesService,
                              ITechniciansService technicianService,
                              IFeatureService featureService,
                              ITestimonialService testmonialService,
                              IHeaderBackgroundService headerBackgroundService,
                              IAboutSectionService aboutSectionService,
                              IUserService userService
            )
        {
            _inboxService = inboxService;
            _bookingService = bookingService;
            _servicesService = servicesService;
            _technicianService = technicianService;
            _featureService = featureService;
            _testmonialService = testmonialService;
            _headerBackgroundService = headerBackgroundService;
            _aboutSectionService = aboutSectionService;
            _userService = userService;
            
        }

        public IActionResult Index()
        {

            ViewBag.TechnicianCount = _technicianService.GetAll().Data.Count;
            ViewBag.ClientCount = _userService.GetAll().Data.Count;
            var allBookingsResult = _bookingService.GetAllBooking(); // Bütün booking-ləri gətiririk

            int acceptedBookingsCount = 0;

            if (allBookingsResult.Success && allBookingsResult.Data != null)
            {
                acceptedBookingsCount = allBookingsResult.Data
                    .Count(b => b.Status != null && b.Status.Equals("Accepted", StringComparison.OrdinalIgnoreCase));
                // və ya daha qısa: .Count(b => string.Equals(b.Status, "Accept", StringComparison.OrdinalIgnoreCase));
            }

            ViewBag.AcceptedBookingsCount = acceptedBookingsCount;
            var aboutResult1 = _aboutSectionService.GetAll();

            if (aboutResult1.Success && aboutResult1.Data != null && aboutResult1.Data.Any())
            {
                // İlk (və yeganə) AboutSection-u alırıq
                ViewBag.ExperienceYears = aboutResult1.Data.First().ExperienceYears;
            }
            else
            {
                ViewBag.ExperienceYears = 0; // və ya default dəyər, məsələn 10
            }
            var techResult = _technicianService.GetAll();

            ViewBag.Technicians = techResult.Success && techResult.Data != null
                ? techResult.Data
                : new List<Technicians>();
            var aboutResult = _aboutSectionService.GetAll();
            ViewBag.AboutSections = aboutResult.Success && aboutResult.Data != null
                ? aboutResult.Data
                : new List<AboutSection>();

            var featureResult = _featureService.GetAll();
            ViewBag.Features=featureResult.Success && featureResult.Data != null
                ? featureResult.Data
                : new List<Feature>();
            var testmonialResult = _testmonialService.GetAll();
            ViewBag.Testmonial = testmonialResult.Success && testmonialResult.Data != null
                ? testmonialResult.Data
                : new List<Testimonial>();
            var headerBackgroundResult = _headerBackgroundService.GetAll();
            ViewBag.HeaderBackground = headerBackgroundResult.Success && headerBackgroundResult.Data != null
                ? headerBackgroundResult.Data
                : new List<HeaderBackground>();

            // === XİDMƏTLƏR (tam Services action-u kimi) ===
            var typesResult = _servicesService.GetAllServiceTypes();
            if (!typesResult.Success || !typesResult.Data.Any())
            {
                ViewBag.ServiceTypes = new List<string>();
                ViewBag.Services = new List<Services>();
                return View();
            }

            ViewBag.ServiceTypes = typesResult.Data;
            var firstType = typesResult.Data.First();
            ViewBag.ActiveType = firstType;

            var servicesResult = _servicesService.GetByServiceType(firstType);
            ViewBag.Services = servicesResult.Success ? servicesResult.Data : new List<Services>();

            return View();


        }
        public IActionResult About()
        {
            var aboutResult = _aboutSectionService.GetAll();
            ViewBag.AboutSections = aboutResult.Success && aboutResult.Data != null
                ? aboutResult.Data
                : new List<AboutSection>();
            var techResult = _technicianService.GetAll();
            ViewBag.Technicians = techResult.Success && techResult.Data != null
                ? techResult.Data
                : new List<Technicians>();
            var typesResult = _servicesService.GetAllServiceTypes();
            if (!typesResult.Success || !typesResult.Data.Any())
            {
                ViewBag.ServiceTypes = new List<string>();
                ViewBag.Services = new List<Services>();
                return View();
            }

            ViewBag.ServiceTypes = typesResult.Data;
            var firstType = typesResult.Data.First();
            ViewBag.ActiveType = firstType;

            var servicesResult = _servicesService.GetByServiceType(firstType);
            ViewBag.Services = servicesResult.Success ? servicesResult.Data : new List<Services>();
          

            var featureResult = _featureService.GetAll();
            ViewBag.Features = featureResult.Success && featureResult.Data != null
                ? featureResult.Data
                : new List<Feature>();
            var testmonialResult = _testmonialService.GetAll();
            ViewBag.Testmonial = testmonialResult.Success && testmonialResult.Data != null
                ? testmonialResult.Data
                : new List<Testimonial>();
            return View();
        }
        public IActionResult Contact() => View();
        public IActionResult Team()
        {
            var technicians = _technicianService.GetAll().Data; // Bütün ustaları gətir
            return View(technicians);
        }
        public IActionResult Services()
        {
            var featureResult = _featureService.GetAll();
            ViewBag.Features = featureResult.Success && featureResult.Data != null
                ? featureResult.Data
                : new List<Feature>();
            var typesResult = _servicesService.GetAllServiceTypes();
            if (!typesResult.Success || !typesResult.Data.Any())
            {
                ViewBag.ServiceTypes = new List<string>();
                ViewBag.Services = new List<Services>();
                return View();
            }

            ViewBag.ServiceTypes = typesResult.Data;
            var firstType = typesResult.Data.First();
            ViewBag.ActiveType = firstType;

            var servicesResult = _servicesService.GetByServiceType(firstType);
            ViewBag.Services = servicesResult.Success ? servicesResult.Data : new List<Services>();

            return View();
        }
        public IActionResult Testimonial()
        {
            var testmonialResult = _testmonialService.GetAll();
            ViewBag.Testmonial = testmonialResult.Success && testmonialResult.Data != null
                ? testmonialResult.Data
                : new List<Testimonial>();
            return View();
        }
        public IActionResult Error() => View();
        [HttpGet]
        public IActionResult GetServicesByType(string type)
        {
            var servicesResult = _servicesService.GetByServiceType(type);
            var featuresResult = _featureService.GetAll(); // ümumi feature-lər

            var response = new
            {
                Services = servicesResult.Success ? servicesResult.Data : new List<Services>(),
                Features = featuresResult.Success ? featuresResult.Data : new List<Feature>()
            };

            return Json(response);
        }
        // === BOOKING GET ===
        [Authorize(AuthenticationSchemes = "UserCookieScheme")]
        public IActionResult Booking(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            ViewBag.UserName = User.Identity?.Name;
            ViewBag.UserEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            return View();
        }


        [HttpPost]
        [Authorize(AuthenticationSchemes = "UserCookieScheme")]
        [ValidateAntiForgeryToken]
        public IActionResult Booking(Booking booking)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.UserName = User.Identity?.Name;
                ViewBag.UserEmail = User.FindFirst(ClaimTypes.Email)?.Value;
                TempData["Error"] = "Zəhmət olmasa xanaları düzgün doldurun.";
                return View(booking);
            }

            // 1. UserId-i Claims-dən alırıq
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized();
            }


            booking.UserName = User.Identity?.Name ?? "Bilinmir";
            booking.UserEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? "email@yoxdur.com";
            booking.UserId = userId;



            var result = _bookingService.AddBooking(booking, userId);

            if (result.Success)
            {
                TempData["Success"] = "Sifarişiniz uğurla yaradıldı! Tezliklə sizinlə əlaqə saxlayacağıq.";
                return RedirectToAction("Index");
            }

            TempData["Error"] = result.Message ?? "Sifariş yaradılarkən xəta baş verdi.";
            ViewBag.UserName = booking.UserName;
            ViewBag.UserEmail = booking.UserEmail;
            return View(booking);
        }



        // === CONTACT POST ===
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(Inbox inbox)
        {
            if (!ModelState.IsValid)
            {
                TempData["error"] = "Xanaları düzgün doldurun!";
                return View("Contact", inbox);
            }

            inbox.MesageTime = DateTime.Now;
            _inboxService.Add(inbox);
            TempData["success"] = "Mesajınız uğurla göndərildi. Tezliklə cavab verəcəyik!";
            return RedirectToAction("Contact");
        }
        [Authorize(AuthenticationSchemes = "UserCookieScheme")]
        public IActionResult MyBookings()
        {
            // 1. Login olmuş user-in ID-sini alırıq
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized();
            }

            // 2. Yalnız bu user-in booking-lərini gətir
            var result = _bookingService.GetByUserId(userId);

            if (!result.Success || result.Data == null || !result.Data.Any())
            {
                TempData["Info"] = "Hələ ki, heç bir sifarişiniz yoxdur.";
                return View(new List<Booking>());
            }

            // 3. Model-i View-ə göndər
            return View(result.Data);
        }
        public IActionResult ServiceDetail(int id)
        {
            var featureResult = _featureService.GetAll();
            ViewBag.Features = featureResult.Success && featureResult.Data != null
                ? featureResult.Data
                : new List<Feature>();
            var result = _servicesService.GetById(id);
            if (!result.Success || result.Data == null)
                return NotFound();

            // Digər xidmətləri ViewBag ilə göndəririk
            ViewBag.OtherServices = _servicesService.GetAll()
                .Data?
                .Where(s => s.Id != id)
                .Take(6)
                .ToList();

            return View(result.Data);
        }
        public IActionResult FeatureDetail(int id)
        {
            var result = _featureService.GetById(id);
            if (!result.Success || result.Data == null)
            {
                TempData["Error"] = "Xüsusiyyət tapılmadı.";
                return RedirectToAction("Index");
            }

            // Əlaqəli digər feature-ləri də göndərək (məsələn sağ/sol tərəfdə "Digər üstünlüklər")
            var otherFeatures = _featureService.GetAll()
                .Data?.Where(f => f.Id != id).Take(4).ToList();

            ViewBag.OtherFeatures = otherFeatures ?? new List<Feature>();

            return View(result.Data);
        }
        public IActionResult HeaderDetail(int id)
        {
            var result = _headerBackgroundService.GetById(id);
            if (!result.Success || result.Data == null)
            {
                TempData["Error"] = "Səhifə tapılmadı.";
                return RedirectToAction("Index");
            }

            // Digər slaydları "Əlaqəli məlumatlar" kimi göstərək
            var others = _headerBackgroundService.GetAll()
                .Data?.Where(x => x.Id != id).Take(3).ToList();

            ViewBag.RelatedHeaders = others ?? new List<HeaderBackground>();

            return View(result.Data);
        }
    }
}