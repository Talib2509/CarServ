// Areas/Admin/Filter/AdminAuthorizeAttribute.cs
using App.BUSINES.Abstract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CarServ.Areas.Admin.Filter
{
    public class AdminAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            // 1. Login olunmayıb?
            if (!context.HttpContext.User.Identity?.IsAuthenticated ?? true)
            {
                var returnUrl = context.HttpContext.Request.Path + context.HttpContext.Request.QueryString;
                context.Result = new RedirectToActionResult("Login", "Auth", new { area = "", returnUrl });
                return;
            }

            // 2. UserId-ni alırıq
            var userIdClaim = context.HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                context.Result = new RedirectToActionResult("Login", "Auth", null);
                return;
            }

            // 3. DB-dən yoxlayırıq: bu user-in OperationClaimId = 1 varmı?
            // DI ilə IUserOperationClaimService inject etmək olmur, ona görə HttpContext-dən alırıq
            var userOperationClaimService = context.HttpContext.RequestServices
                .GetService(typeof(IUserOperationClaimService)) as IUserOperationClaimService;

            if (userOperationClaimService == null)
            {
                context.Result = new RedirectToActionResult("Error", "Home", null);
                return;
            }

            var userClaims = userOperationClaimService.GetAllByUserId(userId).Data;
            var isAdmin = userClaims.Any(x => x.OperationClaimId == 1);

            if (!isAdmin)
            {
                context.Result = new RedirectToActionResult("Error", "Home", new { area = "" });
                return;
            }
        }
    }
}