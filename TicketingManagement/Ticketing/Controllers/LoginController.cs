using MathNet.Numerics.RootFinding;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TicketingBusiness.CompanyService;
using TicketingBusiness.LoginServices;
using TicketingBusiness.UserService;
using TicketingModel.Login;

namespace Ticketing.Controllers
{
    public class LoginController : Controller
    {
        private readonly ILoginService _loginService;
        private readonly IUserService _userService;
        private readonly ICompanyService _companyService;

        public LoginController(ILoginService loginService, IUserService userService, ICompanyService companyService)
        {
            _loginService = loginService;
            _userService = userService;
            _companyService = companyService;
            
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            await SetCompanyLogo(); // set company logo
            return View(new LoginViewModel());
        }


        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Index(LoginViewModel model)
        {

            

            if (!ModelState.IsValid)
                return View(model);

            var user = await _loginService.LoginAsync(model);
            if (user == null)
            {
                await SetCompanyLogo();  // set company logo
                ModelState.AddModelError(nameof(model.UserName), "Invalid username or password");
                return View(model);       
            }



            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), // REQUIRED
                new Claim(ClaimTypes.Name, model.UserName),
                new Claim(ClaimTypes.Email, user.Email ?? ""),
                new Claim("CompanyId", user.CompanyId?.ToString() ?? ""),
                new Claim("BranchId", user.BranchId?.ToString() ?? ""),               
            };

            // Get UserType
            var getUserType = await _loginService.GetUserTypeAsync((int)user.UserTypeId);
            if (getUserType != null)
            {
                claims.Add(new Claim("UserType", getUserType.Name));
            }


            var tenantIdentifier = "";
            if (HttpContext.Items["TenantIdentifier"] != null)
            {
                claims.Add(new Claim(
                    "Tenant",
                    HttpContext.Items["TenantIdentifier"]?.ToString() ?? string.Empty
                ));
            }

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(1)
                });

            return RedirectToAction("Index", "Home");
        }
        //[HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Login");
        }

        private async Task SetCompanyLogo()
        {
            var company = await _companyService.GetAsync();
            ViewBag.LogoPath = company.LogoPath;
        }
    }
}
