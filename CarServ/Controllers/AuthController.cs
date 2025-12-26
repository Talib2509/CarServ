using App.BUSINES.Abstract;
using App.CORE.Entities.Concrete;
using App.CORE.Utilities.Result.Concrete;
using App.ENTITIES.DTOs;
using App.ENTITIES.Models;
using CarServ.Models;
using CarServ.Utilities.Helpers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using ResetPassword = App.ENTITIES.Models.ResetPassword;
using UserForLoginDto = App.ENTITIES.DTOs.UserForLoginDto;
using UserForRegisterDto = App.ENTITIES.DTOs.UserForRegisterDto;

namespace CarServ.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IUserOperationClaimService _userOperationClaimService;
        private readonly IVerificationCodeService _verificationCodeService;
        private static readonly string UserCookieScheme = "UserCookieScheme";
        private static readonly string AdminCookieScheme = "AdminCookieScheme";
        public AuthController(IAuthService authService,
            IUserService userService,
            IHttpClientFactory httpClientFactory, 
            IVerificationCodeService verificationCodeService,IUserOperationClaimService userOperationClaimService)
        {
            _authService = authService;
            _userService = userService;
            _httpClientFactory = httpClientFactory;
            _verificationCodeService = verificationCodeService;
            _userOperationClaimService = userOperationClaimService;
        }


        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

       
        public async Task<IActionResult> LoginPost(UserForLoginDto userForLogin, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Daxil edilən məlumatlar düzgün deyil." });
            }

            var userResult = _authService.Login(userForLogin);
            if (!userResult.Success)
            {
                return Json(new { success = false, message = userResult.Message ?? "Email və ya şifrə yanlışdır." });
            }

            var user = userResult.Data;
            var tokenResult = _authService.CreateAccessToken(user);
            if (!tokenResult.Success || tokenResult.Data?.Token == null)
            {
                return Json(new { success = false, message = "Token yaradılmadı." });
            }

            var token = tokenResult.Data.Token;
            var expiration = tokenResult.Data.Expiration;

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            var claims = jwt.Claims.ToList();
            var fullName = $"{user.FirstName} {user.LastName}".Trim();

            claims.Add(new Claim(ClaimTypes.Name, fullName));
            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
            claims.Add(new Claim(ClaimTypes.Email, user.Email));

            var identity = new ClaimsIdentity(claims, UserCookieScheme); // DİQQƏT: UserCookieScheme
            var principal = new ClaimsPrincipal(identity);

            var props = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = expiration,
                AllowRefresh = true,
                RedirectUri = returnUrl // Burası çox vacibdir!
            };

            await HttpContext.SignInAsync(UserCookieScheme, principal, props);

            // Session məlumatları
            HttpContext.Session.SetString("Token", token);
            HttpContext.Session.SetString("Email", user.Email);
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("FullName", fullName);

            // Əgər returnUrl varsa → ora, yoxsa ana səhifə
            var redirectTo = string.IsNullOrEmpty(returnUrl) || !Url.IsLocalUrl(returnUrl)
                ? "/Home/Index"
                : returnUrl;

            return Json(new
            {
                success = true,
                message = "Xoş gəldiniz, " + fullName + "!",
                redirectUrl = redirectTo
            });
        }
        public IActionResult Register()
        {
            return View();
        }
        public IActionResult AdminLogin(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdminLoginPost(UserForLoginDto userForLogin)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Məlumatlar düzgün doldurulmayıb." });

            var userResult = _authService.Login(userForLogin);
            if (!userResult.Success)
                return Json(new { success = false, message = userResult.Message ?? "Email və ya şifrə yanlışdır." });

            var user = userResult.Data;

            // Admin yoxlaması
            var claimsResult = _userOperationClaimService.GetAllByUserId(user.Id);
            if (!claimsResult.Success || claimsResult.Data == null)
                return Json(new { success = false, message = "İcazələr tapılmadı." });

            bool isAdmin = claimsResult.Data.Any(x => x.OperationClaimId == 1);
            if (!isAdmin)
                return Json(new { success = false, message = "Bu hesab admin hüquqlarına malik deyil." });

            // Token yarat
            var tokenResult = _authService.CreateAccessToken(user);
            if (!tokenResult.Success || tokenResult.Data?.Token == null)
                return Json(new { success = false, message = "Token yaradılmadı." });

            var token = tokenResult.Data.Token;
            var expiration = tokenResult.Data.Expiration;

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);
            var claims = jwt.Claims.ToList();

            var fullName = $"{user.FirstName} {user.LastName}".Trim();
            claims.Add(new Claim(ClaimTypes.Name, fullName));
            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
            claims.Add(new Claim(ClaimTypes.Email, user.Email));
            claims.Add(new Claim(ClaimTypes.Role, "Admin"));

            var identity = new ClaimsIdentity(claims, AdminCookieScheme); // Burda AdminCookieScheme!
            var props = new AuthenticationProperties
            {
                ExpiresUtc = expiration,
                IsPersistent = true,
                AllowRefresh = true
            };

            // BURDA ƏSAS DÜZƏLİŞ!!!
            await HttpContext.SignInAsync(AdminCookieScheme, new ClaimsPrincipal(identity), props);

            HttpContext.Session.SetString("Token", token);
            HttpContext.Session.SetString("FullName", fullName);
            HttpContext.Session.SetInt32("UserId", user.Id);

            return Json(new
            {
                success = true,
                message = "Admin panelə xoş gəldiniz!",
                redirectUrl = "/Admin/Home/Index"
            });
        }


        [HttpPost]
        public IActionResult Register(UserForRegisterDto userForRegisterDto)
        {
            var userExists = _authService.UserExist(userForRegisterDto.Email);
            if (!userExists.Success)
            {
                return BadRequest(userExists);
            }

            var registerResult = _authService.Registr(userForRegisterDto, userForRegisterDto.Password);
            var result = _authService.CreateAccessToken(registerResult.Data);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            ViewData["Email"] = TempData["UserEmail"];
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult ForgotPassword(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return Json(new { Success = false, Message = "Email daxil edin." });

            var resetPassword = new ResetPassword { Email = email };
            var result = _verificationCodeService.SendCodeForgotPassword(resetPassword);

            if (result.Success)
            {
                TempData["UserEmail"] = email;
                return Json(new
                {
                    Success = true,
                    Message = "Doğrulama kodu emailinizə göndərildi.",
                    Url = Url.Action("CheckCode", "Auth")
                });
            }

            return Json(new { Success = false, Message = result.Message });
        }


        [HttpGet]

        public IActionResult CheckCode()
        {
            if (TempData["UserEmail"] == null)
                return RedirectToAction("ForgotPassword");

            // Peek: oxu, amma silmə
            ViewData["Email"] = TempData.Peek("UserEmail");
            return View();
        }
        [HttpPost]
        public IActionResult CheckCode(ResetPassword model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Code) || string.IsNullOrWhiteSpace(model.Email))
                return Json(new { Success = false, Message = "Məlumatlar düzgün deyil." });

            var result = _verificationCodeService.CheckCodeForgotPassword(model);
            if (result.Success)
            {
                TempData["UserEmail"] = model.Email;
                TempData["CodeVerified"] = "true";
                TempData.Keep("UserEmail");
                TempData.Keep("CodeVerified");

                return Json(new
                {
                    Success = true,
                    Message = "Kod təsdiqləndi.",
                    Url = Url.Action("ResetPassword", "Auth", new
                    {
                        email = model.Email,
                        verified = "true"
                    })
                });
            }

            return Json(new { Success = false, Message = result.Message });
        }
        [HttpGet]
        public IActionResult ResetPassword(string email, string verified)
        {
            if (verified != "true" || string.IsNullOrEmpty(email))
            {
                if (TempData.Peek("CodeVerified")?.ToString() != "true" || TempData.Peek("UserEmail") == null)
                    return RedirectToAction("ForgotPassword");

                email = TempData.Peek("UserEmail")?.ToString();
            }
            else
            {
                TempData["UserEmail"] = email;
                TempData["CodeVerified"] = "true";
                TempData.Keep("UserEmail");
                TempData.Keep("CodeVerified");
            }

            ViewData["Email"] = email;
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ResetPassword(ChangePasswordModel model)
        {
            if (TempData.Peek("CodeVerified")?.ToString() != "true" ||
                TempData.Peek("UserEmail")?.ToString() != model.Email)
                return Json(new { Success = false, Message = "İcazə verilməyib." });

            var result = _authService.ChangePassword(model);
            if (result.Success)
            {
                var user = _userService.GetUserByMail(model.Email)?.Data;
                if (user != null)
                    _verificationCodeService.DeleteVerifyCode(user.Id);

                TempData.Clear();
                return Json(new
                {
                    Success = true,
                    Message = "Şifrə uğurla dəyişdirildi.",
                    Url = Url.Action("Login", "Auth")
                });
            }

            return Json(new { Success = false, Message = result.Message });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(UserCookieScheme);
            HttpContext.Session.Clear();

            // Əgər admin paneldən çıxırsa → əsas səhifəyə
            if (HttpContext.Request.Path.StartsWithSegments("/Admin"))
            {
                return RedirectToAction("Index", "Home", new { area = "" });
            }


            return RedirectToAction("Index", "Home");
        }
        public IActionResult AccessDenied()
        {
            return View();
        }
        // AuthController root-da olduğu üçün:
        [HttpGet]
        [HttpGet]
        public async Task<IActionResult> LogoutAndReturnHome()
        {

            await HttpContext.SignOutAsync(UserCookieScheme);
            await HttpContext.SignOutAsync(AdminCookieScheme);

            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Home", new { area = "" });
        }
    }
}