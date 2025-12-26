using App.BUSINES.DependencyResolvers.Autofac;
using App.CORE.DependencyResolvers;
using App.CORE.Extensions;
using App.CORE.Utilities.IoC;
using App.CORE.Utilities.Security.Encryption;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using log4net;
using log4net.Config;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Reflection;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);


// ========= AUTOFAC =========
builder.Host
    .UseServiceProviderFactory(new AutofacServiceProviderFactory())
    .ConfigureContainer<ContainerBuilder>(b =>
    {
        b.RegisterModule(new AutofacBusinessModule());
    });

// ========= MVC =========
builder.Services.AddControllersWithViews();
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();
builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();

// ========= TOKEN OPTIONS =========
var tokenOptions = builder.Configuration
    .GetSection("TokenOptions")
    .Get<App.CORE.Utilities.Security.JWT.TokenOptions>();

// ========= AUTHENTICATION (Yalnız 1 dəfə!) =========
const string AdminCookieScheme = "AdminCookieScheme";
const string UserCookieScheme = "UserCookieScheme";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = UserCookieScheme;  // Default = User
    options.DefaultChallengeScheme = UserCookieScheme;
    options.DefaultSignInScheme = UserCookieScheme;
})
.AddCookie(UserCookieScheme, options =>
{
    options.LoginPath = "/Auth/Login";
    options.LogoutPath = "/Auth/Logout";
    options.AccessDeniedPath = "/Auth/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
    options.Cookie.Name = "CarServUserCookie";
})
.AddCookie(AdminCookieScheme, options =>
{
    options.LoginPath = "/Auth/AdminLogin";
    options.LogoutPath = "/Auth/Logout";
    options.AccessDeniedPath = "/Auth/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(2);
    options.SlidingExpiration = true;
    options.Cookie.Name = "CarServAdminCookie";
})
.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = tokenOptions.Issuer,
        ValidAudience = tokenOptions.Audience,
        IssuerSigningKey = SecurityKeyHelper.CreateSecurityKey(tokenOptions.SecurityKey),
        RoleClaimType = ClaimTypes.Role,
        ClockSkew = TimeSpan.Zero
    };
});

// ========= DEPENDENCY RESOLVERS =========
builder.Services.AddDependencyResolvers(new ICoreModule[]
{
    new CoreModule()
});

// ========= SESSION =========
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});




var app = builder.Build();

// ========= MIDDLEWARE =========
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();           // Session mütləq Authentication-dən əvvəl
app.UseAuthentication();    // Authentication
app.UseAuthorization();     // Authorization

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();