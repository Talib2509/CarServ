using App.BUSINES.Abstract;
using App.CORE.Entities.Concrete;
using App.ENTITIES.Concrete;
using App.ENTITIES.DTOs;
using CarServ.Areas.Admin.Filter;
using CarServ.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarServ.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin", AuthenticationSchemes = "AdminCookieScheme")]
    public class HomeController : Controller
    {
        private readonly IInboxService _inboxService;
        private readonly IBookingService _bookingService;
        private readonly ITechniciansService _technicianService;
        private readonly IWebHostEnvironment _env;
        private readonly IServicesService _servicesService;
        private readonly IUserService _userService;
        private readonly IUserOperationClaimService _userOperationClaimService;
        private readonly IFeatureService _featureService;
        private readonly ITestimonialService _testimonialService;
        private readonly IHeaderBackgroundService _headerBackgroundService;
        private readonly IAboutSectionService _aboutSectionService;

        public HomeController(IInboxService inboxService,
            IBookingService bookingService,
            ITechniciansService techniciansService,
            IWebHostEnvironment webHostEnvironment,
            IServicesService servicesService,
            IUserOperationClaimService userOperationClaimService,
            IUserService userService,
            IFeatureService featureService,
             ITestimonialService testmonialService,
            IHeaderBackgroundService headerBackgroundService,
            IAboutSectionService aboutSectionService

            )
        {
            _inboxService = inboxService;
            _bookingService = bookingService;
            _technicianService = techniciansService;
            _env = webHostEnvironment;
            _servicesService = servicesService; ;
            _userService = userService;
            _userOperationClaimService = userOperationClaimService;
            _featureService = featureService;
            _testimonialService = testmonialService;
            _headerBackgroundService = headerBackgroundService;
            _aboutSectionService = aboutSectionService;

        }
        public IActionResult Index()
        {
            ViewBag.TechnicianCount = _technicianService.GetAll().Data.Count;
            ViewBag.ServiceCount = _servicesService.GetAll().Data.Count;
            ViewBag.BookingCount = _bookingService.GetAllBooking().Data.Count;

            var usersResult = _userService.GetAll();
            if (!usersResult.Success || usersResult.Data == null)
            {
                return View(new List<UserWithRolesViewModel>());
            }

            var userList = new List<UserWithRolesViewModel>();

            foreach (var user in usersResult.Data)
            {
                // Sənin dediyin kimi — GetClaims yalnız Id qaytarır
                var claimsResult = _userService.GetClaims(user);

                var roleNames = new List<string>();

                if (claimsResult.Success && claimsResult.Data != null && claimsResult.Data.Any())
                {
                    foreach (var claim in claimsResult.Data)
                    {
                        // Sənin sistemində:
                        // Id = 1 → User
                        // Id = 2 → Admin
                        if (claim.Id == 1)
                        {
                            roleNames.Add("Admin");
                        }
                        // 1 və ya başqa Id → User sayırıq (əlavə etmirik)
                    }
                }

                // Əgər heç bir Admin claim-i yoxdursa → User
                if (!roleNames.Contains("Admin"))
                {
                    roleNames.Add("User");
                }

                // Təkrarları təmizlə
                roleNames = roleNames.Distinct().ToList();

                userList.Add(new UserWithRolesViewModel
                {
                    User = user,
                    Roles = roleNames
                });
            }

            return View(userList);
        }

        [HttpPost]

        public IActionResult DeleteUser(int id)
        {
            // Mövcud user-i yoxla
            var userResult = _userService.GetUserById(id);
            if (!userResult.Success || userResult.Data == null)
            {
                TempData["Error"] = "İstifadəçi tapılmadı!";
                return RedirectToAction("Index");
            }

            // Admin özünü silməsin
            if (userResult.Data.Email == User.Identity.Name) // və ya Id ilə yoxla
            {
                TempData["Error"] = "Özünüzü silə bilməzsiniz!";
                return RedirectToAction("Index");
            }

            var deleteResult = _userService.Delete(id);
            if (deleteResult.Success)
                TempData["Success"] = "İstifadəçi uğurla silindi.";
            else
                TempData["Error"] = deleteResult.Message ?? "Silinmə zamanı xəta baş verdi.";

            return RedirectToAction("Index");
        }


        public IActionResult Inbox()
        {
            // Bütün mesajları gətiririk
            var messages = _inboxService.GetAll().Data;
            return View(messages);
        }



        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult Bookings()
        {
            var bookings = _bookingService.GetAllBooking().Data;
            ViewBag.StatusList = new List<string> { "Pending", "Accepted", "Rejected" };
            return View(bookings);
        }


        [HttpPost]

        public IActionResult DeleteBooking(int id)
        {
            // Əvvəlcə şəkli silmək üçün entity-ni əldə edirik
            var bookingResult = _bookingService.GetByIdBooking(id);
            if (!bookingResult.Success || bookingResult.Data == null)
            {
                TempData["Error"] = "Feature not found!";
                return RedirectToAction("Features");
            }

            var booking = bookingResult.Data;


            // Servis vasitəsilə sil (id ilə!)
            var deleteResult = _bookingService.DeleteBooking(id);

            if (deleteResult.Success)
            {
                TempData["Success"] = deleteResult.Message;
            }
            else
            {
                TempData["Error"] = deleteResult.Message;
            }

            return RedirectToAction("Bookings");
        }

        [HttpGet]
        public IActionResult GetBookingDetail(int id)
        {
            var result = _bookingService.GetByIdBooking(id);
            if (!result.Success || result.Data == null)
            {
                return Json(new { success = false, message = "Sifariş tapılmadı!" });
            }

            var booking = result.Data;

            return Json(new
            {
                success = true,
                bookingId = booking.BookingId,
                userName = booking.UserName,
                userEmail = booking.UserEmail,

                serviceName = booking.ServiceName,
                serviceDate = booking.ServiceDate.ToString("dd MMMM yyyy, HH:mm"),
                status = booking.Status,

                description = booking.Description ?? "–",

            });
        }

        [HttpPost]
        public IActionResult UpdateStatus(int bookingId, string status)
        {
            var booking = _bookingService.GetByIdBooking(bookingId).Data;
            if (booking != null)
            {
                booking.Status = status;
                _bookingService.UpdateBooking(booking);
            }
            return RedirectToAction("Bookings");
        }
        public IActionResult Technicians()
        {
            var technicians = _technicianService.GetAll().Data; // Bütün ustaları gətir
            return View(technicians);
        }

        [HttpPost]

        public IActionResult DeleteTechnician(int id)
        {
            // Əvvəlcə şəkli silmək üçün entity-ni əldə edirik
            var technicianResult = _technicianService.GetById(id);
            if (!technicianResult.Success || technicianResult.Data == null)
            {
                TempData["Error"] = "Technician not found!";
                return RedirectToAction("Technicians");
            }

            var technician = technicianResult.Data;

            // Şəkli fiziki olaraq sil
            if (!string.IsNullOrEmpty(technician.ImgPath))
            {
                var filePath = Path.Combine(_env.WebRootPath, technician.ImgPath.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            // Servis vasitəsilə sil (id ilə!)
            var deleteResult = _technicianService.Delete(id);

            if (deleteResult.Success)
            {
                TempData["Success"] = deleteResult.Message;
            }
            else
            {
                TempData["Error"] = deleteResult.Message;
            }

            return RedirectToAction("Technicians");
        }

        [HttpPost]
        public IActionResult CreateTechnician(Technicians model, IFormFile ImageFile)
        {
            if (ImageFile != null && ImageFile.Length > 0)
            {
                // Upload folder
                var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/technicians");

                if (!Directory.Exists(uploadFolder))
                    Directory.CreateDirectory(uploadFolder);

                // Unique filename
                var fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                var filePath = Path.Combine(uploadFolder, fileName);

                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(stream);
                }

                model.ImgPath = "/images/technicians/" + fileName;
            }

            _technicianService.Add(model);

            return RedirectToAction("Technicians");
        }

        [HttpGet]
        public IActionResult GetTechnicianDetail(int id)
        {
            var result = _technicianService.GetById(id);
            if (!result.Success || result.Data == null)
            {
                return Json(new { success = false, message = "Technician not found!" });
            }

            var tech = result.Data;

            return Json(new
            {
                success = true,
                id = tech.Id,
                name = tech.Name,
                profession = tech.Profesion,
                description = tech.Description ?? "–",
                imgPath = string.IsNullOrEmpty(tech.ImgPath) ? "/images/no-image.jpg" : tech.ImgPath,

            });
        }

        [HttpGet]
        public IActionResult EditTechnician(int id)
        {
            var result = _technicianService.GetById(id);
            if (!result.Success || result.Data == null)
            {
                return Json(new { success = false, message = "Technician not found!" });
            }
            var tech = result.Data;
            return Json(new
            {
                success = true,
                id = tech.Id,                    // bu mütləq olmalıdır
                name = tech.Name,
                profession = tech.Profesion,
                description = tech.Description ?? "",
                currentImage = tech.ImgPath ?? "/images/no-image.jpg"
            });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateTechnician(TechnicianUpdateVM vm)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                TempData["Error"] = "Doldurma xətası: " + string.Join(", ", errors);
                return RedirectToAction("Technicians");
            }

            var existingResult = _technicianService.GetById(vm.Id);
            if (!existingResult.Success || existingResult.Data == null)
            {
                TempData["Error"] = "Usta tapılmadı!";
                return RedirectToAction("Technicians");
            }

            var technician = existingResult.Data;

            // Məlumatları yenilə
            technician.Name = vm.Name;
            technician.Profesion = vm.Profesion;
            technician.Description = vm.Description;

            // Yeni şəkil gəlibsə
            if (vm.ImageFile != null && vm.ImageFile.Length > 0)
            {
                // Köhnə şəkli sil
                if (!string.IsNullOrEmpty(technician.ImgPath))
                {
                    var oldFilePath = Path.Combine(_env.WebRootPath, technician.ImgPath.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                // Yeni şəkil yüklə
                var folder = Path.Combine(_env.WebRootPath, "images/technicians");
                Directory.CreateDirectory(folder);

                var fileName = Guid.NewGuid() + Path.GetExtension(vm.ImageFile.FileName);
                var filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    vm.ImageFile.CopyTo(stream);
                }

                technician.ImgPath = "/images/technicians/" + fileName;
            }
            // Əgər ImageFile null-dursa → köhnə şəkil qalır

            var updateResult = _technicianService.Update(technician);
            if (updateResult.Success)
            {
                TempData["Success"] = "Usta məlumatları uğurla yeniləndi!";
            }
            else
            {
                TempData["Error"] = updateResult.Message ?? "Yenilənmə zamanı xəta baş verdi.";
            }

            return RedirectToAction("Technicians");
        }

        public IActionResult Services()
        {
            var services = _servicesService.GetAll().Data;

            return View(services);
        }
        [HttpPost]
        public IActionResult CreateService(Services model, IFormFile ImageFile)
        {

            var existService = _servicesService
                .GetAll()
                .Data
                .FirstOrDefault(x => x.ServiceType == model.ServiceType);

            if (existService != null)
            {
                TempData["Error"] = $"{model.ServiceType} tipində servis artıq mövcuddur!";
                return RedirectToAction("Services");
            }

            if (ImageFile != null && ImageFile.Length > 0)
            {
                var uploadFolder = Path.Combine(_env.WebRootPath, "images/services");

                if (!Directory.Exists(uploadFolder))
                    Directory.CreateDirectory(uploadFolder);

                var fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                var filePath = Path.Combine(uploadFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(stream);
                }

                model.ImgPath = "/images/services/" + fileName;
            }

            _servicesService.Add(model);

            TempData["Success"] = "Service added successfully!";
            return RedirectToAction("Services");
        }

        [HttpPost]
        public IActionResult DeleteService(int id)
        {
            var serviceResult = _servicesService.GetById(id);

            if (!serviceResult.Success || serviceResult.Data == null)
            {
                TempData["Error"] = "Service not found!";
                return RedirectToAction("Services");
            }

            var service = serviceResult.Data;

            if (!string.IsNullOrEmpty(service.ImgPath))
            {
                var filePath = Path.Combine(_env.WebRootPath, service.ImgPath.TrimStart('/'));

                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);
            }

            var deleteResult = _servicesService.Delete(id);

            if (deleteResult.Success)
                TempData["Success"] = deleteResult.Message;
            else
                TempData["Error"] = deleteResult.Message;

            return RedirectToAction("Services");
        }

        [HttpGet]
        public IActionResult GetServiceDetail(int id)
        {
            var result = _servicesService.GetById(id);
            if (!result.Success || result.Data == null)
                return Json(new { success = false, message = "Xidmət tapılmadı!" });

            var s = result.Data;
            return Json(new
            {
                success = true,
                id = s.Id,
                servicesName = s.ServicesName,
                serviceType = s.ServiceType,
                price = s.Price,
                durationInMinutes = s.DurationInMinutes,
                description = s.Description ?? "–",

                imgPath = string.IsNullOrEmpty(s.ImgPath) ? "/images/no-image.jpg" : s.ImgPath
            });
        }


        [HttpGet]
        public IActionResult EditService(int id)
        {
            var result = _servicesService.GetById(id);
            if (!result.Success || result.Data == null)
                return Json(new { success = false, message = "Xidmət tapılmadı!" });

            var s = result.Data;
            return Json(new
            {
                success = true,
                id = s.Id,
                servicesName = s.ServicesName,
                serviceType = s.ServiceType,
                price = s.Price,
                durationInMinutes = s.DurationInMinutes,
                description = s.Description ?? "",

                currentImage = string.IsNullOrEmpty(s.ImgPath) ? "/images/no-image.jpg" : s.ImgPath
            });
        }

        // SERVICE UPDATE – POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateService(ServiceUpdateVM vm)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Məlumatlar düzgün doldurulmayıb!";
                return RedirectToAction("Services");
            }

            var result = _servicesService.GetById(vm.Id);
            if (!result.Success || result.Data == null)
            {
                TempData["Error"] = "Xidmət tapılmadı!";
                return RedirectToAction("Services");
            }

            var service = result.Data;

            // Unikallıq yoxlaması (sən istəyirsən)
            var duplicate = _servicesService.GetAll().Data
                .FirstOrDefault(x => x.ServiceType == vm.ServiceType && x.Id != vm.Id);
            if (duplicate != null)
            {
                TempData["Error"] = $"{vm.ServiceType} tipində servis artıq mövcuddur!";
                return RedirectToAction("Services");
            }

            // Sadə yeniləmə
            service.ServicesName = vm.ServicesName;
            service.ServiceType = vm.ServiceType;
            service.Price = vm.Price;
            service.DurationInMinutes = vm.DurationInMinutes;
            service.Description = vm.Description;


            // YALNIZ yeni şəkil varsa dəyişdir
            if (vm.ImageFile != null && vm.ImageFile.Length > 0)
            {
                // Köhnə şəkli sil
                if (!string.IsNullOrEmpty(service.ImgPath))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, service.ImgPath.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                var folder = Path.Combine(_env.WebRootPath, "images/services");
                Directory.CreateDirectory(folder);
                var fileName = Guid.NewGuid() + Path.GetExtension(vm.ImageFile.FileName);
                var filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    vm.ImageFile.CopyTo(stream);
                }

                service.ImgPath = "/images/services/" + fileName;
            }
            // Əgər şəkil yoxdursa → heç nə etmə! Köhnə qalır!

            var updateResult = _servicesService.Update(service);
            if (updateResult.Success)
                TempData["Success"] = "Xidmət uğurla yeniləndi!";
            else
                TempData["Error"] = updateResult.Message ?? "Yenilənmə zamanı xəta.";

            return RedirectToAction("Services");
        }

        public IActionResult Features()
        {
            var features = _featureService.GetAll().Data; // Bütün ustaları gətir
            return View(features);
        }
        // Edit Feature - GET (Modal üçün data qaytarır)
        [HttpGet]
        public IActionResult EditFeature(int id)
        {
            var result = _featureService.GetById(id);
            if (!result.Success || result.Data == null)
            {
                return Json(new { success = false, message = "Feature tapılmadı!" });
            }

            var feature = result.Data;
            return Json(new
            {
                success = true,
                id = feature.Id,
                title = feature.Title,
                description = feature.Description,
                icon = feature.Icon
            });
        }

        // Edit Feature - POST
        [HttpPost]
        public IActionResult UpdateFeature(Feature model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Məlumatlar düzgün doldurulmayıb.";
                return RedirectToAction("Features");
            }

            var result = _featureService.Update(model);
            if (result.Success)
                TempData["Success"] = "Feature uğurla yeniləndi.";
            else
                TempData["Error"] = result.Message ?? "Yenilənmə zamanı xəta.";

            return RedirectToAction("Features");
        }

        [HttpPost]

        public IActionResult DeleteFeature(int id)
        {
            // Əvvəlcə şəkli silmək üçün entity-ni əldə edirik
            var featureResult = _featureService.GetById(id);
            if (!featureResult.Success || featureResult.Data == null)
            {
                TempData["Error"] = "Feature not found!";
                return RedirectToAction("Features");
            }

            var technician = featureResult.Data;


            // Servis vasitəsilə sil (id ilə!)
            var deleteResult = _featureService.Delete(id);

            if (deleteResult.Success)
            {
                TempData["Success"] = deleteResult.Message;
            }
            else
            {
                TempData["Error"] = deleteResult.Message;
            }

            return RedirectToAction("Features");
        }

        [HttpPost]
        public IActionResult CreateFeature(Feature model, IFormFile ImageFile)
        {
            if (ImageFile != null && ImageFile.Length > 0)
            {
                // Upload folder
                var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/features");

                if (!Directory.Exists(uploadFolder))
                    Directory.CreateDirectory(uploadFolder);

                // Unique filename
                var fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                var filePath = Path.Combine(uploadFolder, fileName);

                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(stream);
                }

                model.ImgPath = "/images/features/" + fileName;
            }

            _featureService.Add(model);

            return RedirectToAction("Features");
        }
        // Testimonials
        public IActionResult Testimonials()
        {
            var testimonials = _testimonialService.GetAll().Data;
            return View(testimonials);
        }

        [HttpPost]
        public IActionResult CreateTestimonial(Testimonial model, IFormFile ImageFile)
        {
            if (ImageFile != null && ImageFile.Length > 0)
            {
                var uploadFolder = Path.Combine(_env.WebRootPath, "images/testimonials");
                if (!Directory.Exists(uploadFolder))
                    Directory.CreateDirectory(uploadFolder);

                var fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                var filePath = Path.Combine(uploadFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(stream);
                }
                model.ImagePath = "/images/testimonials/" + fileName;
            }

            model.CreatedAt = DateTime.Now;
            _testimonialService.Add(model);
            TempData["Success"] = "Rəy uğurla əlavə edildi.";
            return RedirectToAction("Testimonials");
        }
        // === TESTIMONIAL DETAIL (Modal üçün) ===
        [HttpGet]
        public IActionResult GetTestimonialDetail(int id)
        {
            var result = _testimonialService.GetById(id);
            if (!result.Success || result.Data == null)
            {
                return Json(new { success = false, message = "Rəy tapılmadı!" });
            }

            var t = result.Data;
            return Json(new
            {
                success = true,
                id = t.Id,
                fullName = t.FullName,
                profesion = t.Profesion,
                comment = t.Comment,
                rating = t.Rating,
                imagePath = string.IsNullOrEmpty(t.ImagePath) ? "/images/no-image.jpg" : t.ImagePath,
                createdAt = t.CreatedAt.ToString("dd MMMM yyyy")
            });
        }
        // === TESTIMONIAL EDIT (Modal üçün data) ===
        [HttpGet]
        public IActionResult EditTestimonial(int id)
        {
            var result = _testimonialService.GetById(id);
            if (!result.Success || result.Data == null)
            {
                return Json(new { success = false, message = "Rəy tapılmadı!" });
            }

            var t = result.Data;
            return Json(new
            {
                success = true,
                id = t.Id,
                fullName = t.FullName,
                profesion = t.Profesion,
                comment = t.Comment,
                rating = t.Rating,
                currentImage = string.IsNullOrEmpty(t.ImagePath) ? "/images/no-image.jpg" : t.ImagePath
            });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateTestimonial(TestimonialUpdateVM vm)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                TempData["Error"] = "Doldurma xətası: " + string.Join(", ", errors);
                return RedirectToAction("Testimonials");
            }

            var existingResult = _testimonialService.GetById(vm.Id);
            if (!existingResult.Success || existingResult.Data == null)
            {
                TempData["Error"] = "Rəy tapılmadı!";
                return RedirectToAction("Testimonials");
            }

            var testimonial = existingResult.Data;

            testimonial.FullName = vm.FullName;
            testimonial.Profesion = vm.Profesion;
            testimonial.Comment = vm.Comment;
            testimonial.Rating = vm.Rating;

            // Şəkil dəyişdirilibsə
            if (vm.ImageFile != null && vm.ImageFile.Length > 0)
            {
                // Köhnə şəkli sil
                if (!string.IsNullOrEmpty(testimonial.ImagePath))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, testimonial.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                var folder = Path.Combine(_env.WebRootPath, "images/testimonials");
                Directory.CreateDirectory(folder);
                var fileName = Guid.NewGuid() + Path.GetExtension(vm.ImageFile.FileName);
                var filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    vm.ImageFile.CopyTo(stream);
                }
                testimonial.ImagePath = "/images/testimonials/" + fileName;
            }

            var updateResult = _testimonialService.Update(testimonial);
            if (updateResult.Success)
                TempData["Success"] = "Rəy uğurla yeniləndi!";
            else
                TempData["Error"] = updateResult.Message ?? "Yenilənmə zamanı xəta.";

            return RedirectToAction("Testimonials");
        }

        [HttpPost]
        public IActionResult DeleteTestimonial(int id)
        {
            var result = _testimonialService.GetById(id);
            if (!result.Success || result.Data == null)
            {
                TempData["Error"] = "Rəy tapılmadı!";
                return RedirectToAction("Testimonials");
            }

            var testimonial = result.Data;

            // Şəkli sil
            if (!string.IsNullOrEmpty(testimonial.ImagePath))
            {
                var filePath = Path.Combine(_env.WebRootPath, testimonial.ImagePath.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);
            }

            _testimonialService.Delete(id);
            TempData["Success"] = "Rəy silindi.";
            return RedirectToAction("Testimonials");
        }


        public IActionResult HeaderBackgrounds()
        {
            var backgrounds = _headerBackgroundService.GetAll().Data;
            return View(backgrounds);
        }

        [HttpGet]
        public IActionResult GetHeaderBackgroundDetail(int id)
        {
            var result = _headerBackgroundService.GetById(id);
            if (!result.Success || result.Data == null)
            {
                return Json(new { success = false, message = "Fon tapılmadı!" });
            }
            var bg = result.Data;
            return Json(new
            {
                success = true,
                id = bg.Id,
                name = bg.Name,
                description = bg.Description ?? "–",
                mainImage = string.IsNullOrEmpty(bg.ImgPath) ? "/images/no-image.jpg" : bg.ImgPath,
                backgroundImage = string.IsNullOrEmpty(bg.Background) ? "/images/no-image.jpg" : bg.Background
            });
        }


        [HttpGet]
        public IActionResult EditHeaderBackground(int id)
        {
            var result = _headerBackgroundService.GetById(id);
            if (!result.Success || result.Data == null)
            {
                return Json(new { success = false, message = "Fon tapılmadı!" });
            }
            var bg = result.Data;
            return Json(new
            {
                success = true,
                id = bg.Id,
                name = bg.Name,
                description = bg.Description ?? "",
                currentMainImage = bg.ImgPath ?? "/images/no-image.jpg",
                currentBackgroundImage = bg.Background ?? "/images/no-image.jpg"
            });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateHeaderBackground(HeaderBackgroundUpdateVM vm)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Məlumatlar düzgün doldurulmayıb.";
                return RedirectToAction("HeaderBackgrounds");
            }

            var existing = _headerBackgroundService.GetById(vm.Id).Data;
            if (existing == null)
            {
                TempData["Error"] = "Fon tapılmadı!";
                return RedirectToAction("HeaderBackgrounds");
            }

            // Dəyərləri yenilə
            existing.Name = vm.Name;
            existing.Description = vm.Description;

            // MainImage (logo/icon)
            if (vm.MainImage != null && vm.MainImage.Length > 0)
            {
                // Köhnəni sil
                if (!string.IsNullOrEmpty(existing.ImgPath))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, existing.ImgPath.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                }

                var folder = Path.Combine(_env.WebRootPath, "images/headerbackgrounds");
                Directory.CreateDirectory(folder);
                var fileName = Guid.NewGuid() + Path.GetExtension(vm.MainImage.FileName);
                var filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    vm.MainImage.CopyTo(stream);
                }

                existing.ImgPath = "/images/headerbackgrounds/" + fileName;
            }

            // BackgroundImage (hero)
            if (vm.BackgroundImage != null && vm.BackgroundImage.Length > 0)
            {
                if (!string.IsNullOrEmpty(existing.Background))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, existing.Background.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                }

                var folder = Path.Combine(_env.WebRootPath, "images/headerbackgrounds");
                Directory.CreateDirectory(folder);
                var fileName = "bg_" + Guid.NewGuid() + Path.GetExtension(vm.BackgroundImage.FileName);
                var filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    vm.BackgroundImage.CopyTo(stream);
                }

                existing.Background = "/images/headerbackgrounds/" + fileName;
            }

            var result = _headerBackgroundService.Update(existing);
            if (result.Success)
                TempData["Success"] = "Fon uğurla yeniləndi!";
            else
                TempData["Error"] = result.Message ?? "Xəta baş verdi.";

            return RedirectToAction("HeaderBackgrounds");
        }
        [HttpPost]

        public IActionResult CreateHeaderBackground(HeaderBackground model, IFormFile MainImage, IFormFile BackgroundImage)
        {
            // Əsas şəkil
            if (MainImage != null && MainImage.Length > 0)
            {
                var folder = Path.Combine(_env.WebRootPath, "images/headerbackgrounds");
                Directory.CreateDirectory(folder);

                var fileName = Guid.NewGuid() + Path.GetExtension(MainImage.FileName);
                var filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    MainImage.CopyTo(stream);
                }
                model.ImgPath = "/images/headerbackgrounds/" + fileName;
            }

            // İkinci fon şəkli (overlay, pattern və s.)
            if (BackgroundImage != null && BackgroundImage.Length > 0)
            {
                var folder = Path.Combine(_env.WebRootPath, "images/headerbackgrounds");
                Directory.CreateDirectory(folder);

                var fileName = "overlay_" + Guid.NewGuid() + Path.GetExtension(BackgroundImage.FileName);
                var filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    BackgroundImage.CopyTo(stream);
                }
                model.Background = "/images/headerbackgrounds/" + fileName;
            }

            // Ən azı birini doldur
            if (string.IsNullOrEmpty(model.ImgPath) && string.IsNullOrEmpty(model.Background))
            {
                TempData["Error"] = "Ən azı bir şəkil seçməlisiniz!";
                return RedirectToAction("HeaderBackgrounds");
            }

            var result = _headerBackgroundService.Add(model);
            if (result.Success)
                TempData["Success"] = "Fon uğurla əlavə edildi.";
            else
                TempData["Error"] = result.Message;

            return RedirectToAction("HeaderBackgrounds");
        }


        [HttpPost]
        public IActionResult DeleteHeaderBackground(int id)
        {
            var bgResult = _headerBackgroundService.GetById(id);
            if (!bgResult.Success || bgResult.Data == null)
            {
                TempData["Error"] = "Fon tapılmadı!";
                return RedirectToAction("HeaderBackgrounds");
            }

            var background = bgResult.Data;

            // Şəkli fiziki olaraq sil
            if (!string.IsNullOrEmpty(background.ImgPath))
            {
                var filePath = Path.Combine(_env.WebRootPath, background.ImgPath.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);
            }

            var deleteResult = _headerBackgroundService.Delete(id);
            if (deleteResult.Success)
                TempData["Success"] = deleteResult.Message;
            else
                TempData["Error"] = deleteResult.Message;

            return RedirectToAction("HeaderBackgrounds");
        }


        public IActionResult AboutSections()
        {
            var aboutSections = _aboutSectionService.GetAll().Data;
            return View(aboutSections);
        }

        [HttpPost]
        public IActionResult DeleteAboutSection(int id)
        {
            var aboutSectionResult = _aboutSectionService.GetById(id);
            if (!aboutSectionResult.Success || aboutSectionResult.Data == null)
            {
                TempData["Error"] = "About section not found!";
                return RedirectToAction("AboutSections");
            }
            var aboutSection = aboutSectionResult.Data;
            if (!string.IsNullOrEmpty(aboutSection.ImgPath))
            {
                var filePath = Path.Combine(_env.WebRootPath, aboutSection.ImgPath.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
            var deleteResult = _aboutSectionService.Delete(id);
            if (deleteResult.Success)
            {
                TempData["Success"] = deleteResult.Message;
            }
            else
            {
                TempData["Error"] = deleteResult.Message;
            }
            return RedirectToAction("AboutSections");
        }

        [HttpPost]
        public IActionResult CreateAboutSection(AboutSection model, IFormFile ImageFile)
        {
            // Əvvəlcə bazada artıq bir AboutSection olub-olmadığını yoxla
            var existingCount = _aboutSectionService.GetAll().Data.Count;

            if (existingCount >= 1)
            {
                TempData["Error"] = "Artıq bir 'About' bölməsi mövcuddur. Yeni əlavə etmək üçün əvvəlcə mövcudu silin.";
                return RedirectToAction("AboutSections");
            }

            // Şəkil yükləmə hissəsi (dəyişməz)
            if (ImageFile != null && ImageFile.Length > 0)
            {
                var uploadFolder = Path.Combine(_env.WebRootPath, "images/aboutsections");
                if (!Directory.Exists(uploadFolder))
                    Directory.CreateDirectory(uploadFolder);

                var fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                var filePath = Path.Combine(uploadFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(stream);
                }

                model.ImgPath = "/images/aboutsections/" + fileName;
            }

            var result = _aboutSectionService.Add(model);

            if (result.Success)
                TempData["Success"] = "About bölməsi uğurla əlavə edildi.";
            else
                TempData["Error"] = result.Message ?? "Əlavə etmə zamanı xəta baş verdi.";

            return RedirectToAction("AboutSections");
        }

        [HttpGet]
        public IActionResult GetAboutSectionDetail(int id)
        {
            var result = _aboutSectionService.GetById(id);
            if (!result.Success || result.Data == null)
            {
                return Json(new { success = false, message = "About section not found!" });
            }
            var section = result.Data;
            return Json(new
            {
                success = true,
                id = section.Id,
                mainTitle = section.MainTitle,
                experienceYears = section.ExperienceYears,
                description = section.Description ?? "–",
                imgPath = string.IsNullOrEmpty(section.ImgPath) ? "/images/no-image.jpg" : section.ImgPath,

                address = section.Address ?? "–",
                phone = section.Phone ?? "–",
                weekdaysHours = section.WeekdaysHours ?? "–",
                weekendHours = section.WeekendHours ?? "–",
                facebookUrl = section.FacebookUrl,
                twitterUrl = section.TwitterUrl,
                linkedInUrl = section.LinkedInUrl,
                instagramUrl = section.InstagramUrl,
                emailUrl=section.EmailUrl
            });
        }

        [HttpGet]
        public IActionResult EditAboutSection(int id)
        {
            var result = _aboutSectionService.GetById(id);
            if (!result.Success || result.Data == null)
            {
                return Json(new { success = false, message = "About section not found!" });
            }
            var section = result.Data;
            return Json(new
            {
                success = true,
                id = section.Id,
                mainTitle = section.MainTitle,
                experienceYears = section.ExperienceYears,
                description = section.Description ?? "",
                currentImage = section.ImgPath ?? "/images/no-image.jpg",
                address = section.Address ?? "",
                phone = section.Phone ?? "",
                weekdaysHours = section.WeekdaysHours ?? "",
                weekendHours = section.WeekendHours ?? "",
                facebookUrl = section.FacebookUrl ?? "",
                twitterUrl = section.TwitterUrl ?? "",
                linkedInUrl = section.LinkedInUrl ?? "",
                instagramUrl = section.InstagramUrl ?? "",
                emailUrl=section.EmailUrl ?? " "
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateAboutSection(AboutSectionUpdateVM vm)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                TempData["Error"] = "Doldurma xətası: " + string.Join(", ", errors);
                return RedirectToAction("AboutSections");
            }
            var existingResult = _aboutSectionService.GetById(vm.Id);
            if (!existingResult.Success || existingResult.Data == null)
            {
                TempData["Error"] = "About section tapılmadı!";
                return RedirectToAction("AboutSections");
            }
            var aboutSection = existingResult.Data;
            aboutSection.MainTitle = vm.MainTitle;
            aboutSection.ExperienceYears = vm.ExperienceYears;
            aboutSection.Description = vm.Description;
            aboutSection.Address = vm.Address;
            aboutSection.WeekdaysHours = vm.WeekdaysHours;
            aboutSection.WeekendHours = vm.WeekendHours;
            aboutSection.Phone = vm.Phone;
            aboutSection.FacebookUrl = vm.FacebookUrl;
            aboutSection.TwitterUrl = vm.TwitterUrl;
            aboutSection.LinkedInUrl = vm.LinkedInUrl;
            aboutSection.InstagramUrl = vm.InstagramUrl;
            aboutSection.EmailUrl= vm.EmailUrl;
            if (vm.ImageFile != null && vm.ImageFile.Length > 0)
            {
                if (!string.IsNullOrEmpty(aboutSection.ImgPath))
                {
                    var oldFilePath = Path.Combine(_env.WebRootPath, aboutSection.ImgPath.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }
                var folder = Path.Combine(_env.WebRootPath, "images/aboutsections");
                Directory.CreateDirectory(folder);
                var fileName = Guid.NewGuid() + Path.GetExtension(vm.ImageFile.FileName);
                var filePath = Path.Combine(folder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    vm.ImageFile.CopyTo(stream);
                }
                aboutSection.ImgPath = "/images/aboutsections/" + fileName;
            }
            var updateResult = _aboutSectionService.Update(aboutSection);
            if (updateResult.Success)
            {
                TempData["Success"] = "About section məlumatları uğurla yeniləndi!";
            }
            else
            {
                TempData["Error"] = updateResult.Message ?? "Yenilənmə zamanı xəta baş verdi.";
            }
            return RedirectToAction("AboutSections");
        }
    }
}
