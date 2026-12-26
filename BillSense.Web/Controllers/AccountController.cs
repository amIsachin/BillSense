using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace BillSense.Web.Controllers
{
    public class AccountController(IConfiguration configuration) : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("limited")]
        public async Task<IActionResult> Login(string password)
        {
            var expected = configuration["Demo:Password"];
            if (string.IsNullOrEmpty(expected) || password != expected)
            {
                ViewBag.Error = "Wrong password.";
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, "demo")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(new ClaimsPrincipal(identity));

            return RedirectToAction("Index", "Dashboard");
        }
    }
}
